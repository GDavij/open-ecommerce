using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.Commands.Invoicing;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Enums;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Events;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Contracts.Http.Commands;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Http.Queries;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Entities;
using Core.Modules.Shipping.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.Shipping.Application.Handlers;

public class ShippingHandler
{
    public static async Task<ShipmentResponse> Handle(
        DispatchShipmentCommand command,
        IShippingContext context,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var address = new RecipientAddress
        {
            Street = command.Street,
            Number = command.Number,
            Complement = command.Complement,
            Neighborhood = command.Neighborhood,
            City = command.City,
            State = command.State,
            PostalCode = command.PostalCode
        };

        var shipment = Shipment.Create(
            command.OrderId,
            command.CarrierName,
            address,
            estimatedDelivery: command.EstimatedDeliveryTime);

        shipment.Dispatch(command.CourierId, command.EstimatedDeliveryTime);

        await context.Shipments.AddAsync(shipment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await bus.PublishAsync(ShipmentCreatedIntegrationEvent.CreateEvent(new ShipmentCreatedDto
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            CarrierName = shipment.CarrierName,
            CreatedAt = shipment.CreatedAt
        }));

        return MapToShipmentResponse(shipment);
    }

    public static async Task<DeviceSubscriptionResponse?> Handle(
        RegisterDeviceSubscriptionCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var trackingNumber = command.TrackingNumber.Trim().ToUpperInvariant();
        var shipment = await context.Shipments
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber, cancellationToken);

        if (shipment is null)
            return null;

        var existing = await context.DeviceSubscriptions
            .FirstOrDefaultAsync(
                s => s.TrackingNumber == trackingNumber && s.Endpoint == command.Endpoint.Trim(),
                cancellationToken);

        if (existing is null)
        {
            var subscription = DeviceSubscription.Register(
                command.Endpoint,
                command.P256dh,
                command.Auth,
                trackingNumber);
            await context.DeviceSubscriptions.AddAsync(subscription, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            return new DeviceSubscriptionResponse
            {
                Id = subscription.Id,
                TrackingNumber = subscription.TrackingNumber
            };
        }

        existing.RefreshKeys(command.P256dh, command.Auth);
        await context.SaveChangesAsync(cancellationToken);
        return new DeviceSubscriptionResponse
        {
            Id = existing.Id,
            TrackingNumber = existing.TrackingNumber
        };
    }

    public static async Task<WaypointResponse> Handle(
        RecordWaypointCommand command,
        IShippingContext context,
        ITrackingBroadcastService broadcastService,
        CancellationToken cancellationToken)
    {
        var shipment = await context.Shipments
            .Include(s => s.Waypoints)
            .FirstOrDefaultAsync(s => s.Id == command.ShipmentId, cancellationToken);

        if (shipment is null)
            throw new InvalidOperationException($"Shipment with id {command.ShipmentId} not found.");

        if (shipment.Status == Domain.Enums.ShipmentStatus.Dispatched)
        {
            shipment.MarkInTransit();
        }

        var waypoint = shipment.AddWaypoint(command.Latitude, command.Longitude, command.Speed, command.Heading);
        AddedAggregate.Track(context, waypoint);
        await context.SaveChangesAsync(cancellationToken);

        await broadcastService.BroadcastLocationUpdateAsync(
            shipment.TrackingNumber,
            command.Latitude,
            command.Longitude,
            command.Speed,
            command.Heading,
            cancellationToken);

        return new WaypointResponse
        {
            Id = waypoint.Id,
            ShipmentId = waypoint.ShipmentId,
            Latitude = waypoint.Latitude,
            Longitude = waypoint.Longitude,
            Speed = waypoint.Speed,
            Heading = waypoint.Heading,
            RecordedAt = waypoint.RecordedAt
        };
    }

    public static async Task<ShipmentResponse> Handle(
        DeliverShipmentCommand command,
        IShippingContext context,
        IMessageBus bus,
        ITrackingBroadcastService broadcastService,
        CancellationToken cancellationToken)
    {
        var shipment = await context.Shipments
            .FirstOrDefaultAsync(s => s.Id == command.ShipmentId, cancellationToken);

        if (shipment is null)
            throw new InvalidOperationException($"Shipment with id {command.ShipmentId} not found.");

        shipment.Deliver(command.VerificationCode, command.DeliveryNotes, command.ProofPhotoUrl);
        await context.SaveChangesAsync(cancellationToken);

        await broadcastService.BroadcastStatusChangedAsync(shipment.TrackingNumber, "Delivered", cancellationToken);

        await bus.PublishAsync(ShipmentDeliveredIntegrationEvent.CreateEvent(new ShipmentDeliveredDto
        {
            ShipmentId = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            DeliveredAt = shipment.DeliveredAt ?? DateTime.UtcNow
        }));

        return MapToShipmentResponse(shipment);
    }

    public static async Task<ShipmentTrackingResponse?> Handle(
        GetShipmentTrackingQuery query,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var shipmentQuery = context.Shipments.Include(s => s.Waypoints).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.TrackingNumber))
        {
            shipmentQuery = shipmentQuery.Where(s => s.TrackingNumber == query.TrackingNumber.ToUpperInvariant());
        }
        else if (query.ShipmentId.HasValue)
        {
            shipmentQuery = shipmentQuery.Where(s => s.Id == query.ShipmentId.Value);
        }

        var shipment = await shipmentQuery.FirstOrDefaultAsync(cancellationToken);
        if (shipment is null)
            return null;

        var waypoints = shipment.Waypoints
            .OrderBy(w => w.RecordedAt)
            .Select(w => new WaypointResponse
            {
                Id = w.Id,
                ShipmentId = w.ShipmentId,
                Latitude = w.Latitude,
                Longitude = w.Longitude,
                Speed = w.Speed,
                Heading = w.Heading,
                RecordedAt = w.RecordedAt
            })
            .ToList();

        var lastLocation = waypoints.LastOrDefault();

        return new ShipmentTrackingResponse
        {
            Id = shipment.Id,
            OrderId = shipment.OrderId,
            TrackingNumber = shipment.TrackingNumber,
            DeliveryVerificationCode = shipment.DeliveryVerificationCode,
            Status = shipment.Status.ToString(),
            FiscalAccessKey = shipment.FiscalAccessKey,
            FiscalIntakeStatus = shipment.FiscalIntakeStatus.ToString(),
            CarrierName = shipment.CarrierName,
            EstimatedDeliveryTime = shipment.EstimatedDeliveryTime,
            LastKnownLocation = lastLocation,
            RouteHistory = waypoints
        };
    }

    public static async Task<FiscalIntakeResponse> Handle(
        VerifyShipmentFiscalIntakeCommand command,
        IShippingContext context,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var shipment = await context.Shipments
            .FirstOrDefaultAsync(s => s.Id == command.ShipmentId, cancellationToken);

        if (shipment is null)
            throw new InvalidOperationException($"Shipment with id {command.ShipmentId} not found.");

        var analysis = await bus.InvokeAsync<AnalyzeFiscalDocumentIntegrationResponse>(
            new AnalyzeFiscalDocumentIntegrationCommand(command.DanfeDocumentContent, command.ProviderName),
            cancellationToken);

        bool isApproved = analysis.IsAccessKeyChecksumValid && analysis.TotalAmount > 0;

        if (isApproved)
        {
            shipment.ApproveFiscalIntake(analysis.AccessKey, $"DANFE approved via {analysis.Provider} OCR & SEFAZ check digits: {analysis.ValidationMessage}");

            await bus.PublishAsync(ShipmentFiscalIntakeApprovedIntegrationEvent.CreateEvent(new ShipmentFiscalIntakeApprovedDto
            {
                ShipmentId = shipment.Id,
                OrderId = shipment.OrderId,
                TrackingNumber = shipment.TrackingNumber,
                FiscalAccessKey = shipment.FiscalAccessKey!,
                CarrierName = shipment.CarrierName,
                ExtractedConfidence = analysis.ConfidenceScore,
                Notes = shipment.FiscalIntakeNotes,
                VerifiedAt = shipment.FiscalIntakeVerifiedAt ?? DateTime.UtcNow
            }));
        }
        else
        {
            shipment.RejectFiscalIntake(string.IsNullOrWhiteSpace(analysis.ValidationMessage)
                ? "Fiscal document verification failed check digit or tax balance rules."
                : analysis.ValidationMessage);
        }

        await context.SaveChangesAsync(cancellationToken);

        return new FiscalIntakeResponse
        {
            ShipmentId = shipment.Id,
            TrackingNumber = shipment.TrackingNumber,
            FiscalAccessKey = shipment.FiscalAccessKey,
            FiscalIntakeStatus = shipment.FiscalIntakeStatus.ToString(),
            IsApproved = isApproved,
            Notes = shipment.FiscalIntakeNotes,
            ExtractedConfidence = analysis.ConfidenceScore,
            VerifiedAt = shipment.FiscalIntakeVerifiedAt
        };
    }

    public static async Task<ShipmentResponse> Handle(
        RecordDeliveryFailureCommand command,
        IShippingContext context,
        IMessageBus bus,
        ITrackingBroadcastService broadcastService,
        CancellationToken cancellationToken)
    {
        var shipment = await context.Shipments.FirstOrDefaultAsync(s => s.Id == command.ShipmentId, cancellationToken);
        if (shipment is null)
            throw new InvalidOperationException($"Shipment with id {command.ShipmentId} not found.");

        var failureReason = command.Reason ?? DeliveryFailureReason.Other;
        shipment.RecordDeliveryAttemptFailed(failureReason, command.Notes, command.ProofPhotoUrl);
        await context.SaveChangesAsync(cancellationToken);

        await broadcastService.BroadcastStatusChangedAsync(shipment.TrackingNumber, shipment.Status.ToString(), cancellationToken);

        if (shipment.Status == ShipmentStatus.ReturnedToSender)
        {
            await bus.PublishAsync(ShipmentReturnedToSenderIntegrationEvent.CreateEvent(new ShipmentReturnedToSenderDto
            {
                ShipmentId = shipment.Id,
                OrderId = shipment.OrderId,
                TrackingNumber = shipment.TrackingNumber,
                Reason = shipment.LastDeliveryFailureReason ?? failureReason.ToString(),
                TotalAttempts = shipment.DeliveryAttemptsCount,
                ReturnedAt = DateTime.UtcNow
            }));
        }
        else
        {
            await bus.PublishAsync(ShipmentDeliveryFailedIntegrationEvent.CreateEvent(new ShipmentDeliveryFailedDto
            {
                ShipmentId = shipment.Id,
                OrderId = shipment.OrderId,
                TrackingNumber = shipment.TrackingNumber,
                Reason = failureReason,
                AttemptNumber = shipment.DeliveryAttemptsCount,
                Notes = command.Notes,
                ProofPhotoUrl = command.ProofPhotoUrl,
                AttemptedAt = DateTime.UtcNow
            }));
        }

        return MapToShipmentResponse(shipment);
    }

    public static async Task<DeliveryManifestResponse> Handle(
        CreateDeliveryManifestCommand command,
        IShippingContext context,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var manifest = DeliveryManifest.Create(command.CourierId, notes: command.Notes);

        int seq = 1;
        foreach (var shipmentId in command.ShipmentIds.Distinct())
        {
            var shipment = await context.Shipments.FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);
            if (shipment is null)
                throw new InvalidOperationException($"Shipment {shipmentId} not found.");

            manifest.AddStop(shipmentId, seq++);
        }

        await context.DeliveryManifests.AddAsync(manifest, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await bus.PublishAsync(DeliveryManifestCreatedIntegrationEvent.CreateEvent(new DeliveryManifestCreatedDto
        {
            ManifestId = manifest.Id,
            ManifestNumber = manifest.ManifestNumber,
            CourierId = manifest.CourierId,
            TotalStops = manifest.Stops.Count,
            ShipmentIds = manifest.Stops.Select(s => s.ShipmentId).ToList(),
            CreatedAt = manifest.CreatedAt
        }));

        return MapToDeliveryManifestResponse(manifest);
    }

    public static async Task<DeliveryManifestResponse> Handle(
        DispatchDeliveryManifestCommand command,
        IShippingContext context,
        IMessageBus bus,
        CancellationToken cancellationToken)
    {
        var manifest = await context.DeliveryManifests
            .Include(m => m.Stops)
            .FirstOrDefaultAsync(m => m.Id == command.ManifestId, cancellationToken);

        if (manifest is null)
            throw new InvalidOperationException($"Delivery manifest {command.ManifestId} not found.");

        manifest.Dispatch();

        foreach (var stop in manifest.Stops)
        {
            var shipment = await context.Shipments.FirstOrDefaultAsync(s => s.Id == stop.ShipmentId, cancellationToken);
            if (shipment != null)
            {
                if (shipment.Status == ShipmentStatus.Preparing)
                {
                    shipment.Dispatch(manifest.CourierId);
                }
                shipment.MarkOutForDelivery();
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        await bus.PublishAsync(DeliveryManifestDispatchedIntegrationEvent.CreateEvent(new DeliveryManifestDispatchedDto
        {
            ManifestId = manifest.Id,
            ManifestNumber = manifest.ManifestNumber,
            CourierId = manifest.CourierId,
            TotalStops = manifest.Stops.Count,
            DispatchedAt = manifest.DispatchedAt ?? DateTime.UtcNow
        }));

        return MapToDeliveryManifestResponse(manifest);
    }

    public static async Task<DeliveryManifestResponse> Handle(
        CompleteManifestStopCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var manifest = await context.DeliveryManifests
            .Include(m => m.Stops)
            .FirstOrDefaultAsync(m => m.Id == command.ManifestId, cancellationToken);

        if (manifest is null)
            throw new InvalidOperationException($"Delivery manifest {command.ManifestId} not found.");

        manifest.CompleteStop(command.ShipmentId);
        await context.SaveChangesAsync(cancellationToken);

        return MapToDeliveryManifestResponse(manifest);
    }

    public static async Task<DeliveryManifestResponse?> Handle(
        GetDeliveryManifestByIdQuery query,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var manifest = await context.DeliveryManifests
            .Include(m => m.Stops)
            .FirstOrDefaultAsync(m => m.Id == query.ManifestId, cancellationToken);

        return manifest is null ? null : MapToDeliveryManifestResponse(manifest);
    }

    public static async Task<IReadOnlyList<DeliveryManifestResponse>> Handle(
        GetDeliveryManifestsQuery query,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var dbQuery = context.DeliveryManifests
            .Include(m => m.Stops)
            .AsNoTracking();

        if (query.CourierId.HasValue)
        {
            dbQuery = dbQuery.Where(m => m.CourierId == query.CourierId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<DeliveryManifestStatus>(query.Status, true, out var status))
        {
            dbQuery = dbQuery.Where(m => m.Status == status);
        }

        var manifests = await dbQuery
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(cancellationToken);

        return manifests.Select(MapToDeliveryManifestResponse).ToList();
    }

    private static ShipmentResponse MapToShipmentResponse(Shipment shipment) => new()
    {
        Id = shipment.Id,
        OrderId = shipment.OrderId,
        TrackingNumber = shipment.TrackingNumber,
        DeliveryVerificationCode = shipment.DeliveryVerificationCode,
        Status = shipment.Status.ToString(),
        FiscalAccessKey = shipment.FiscalAccessKey,
        FiscalIntakeStatus = shipment.FiscalIntakeStatus.ToString(),
        CarrierName = shipment.CarrierName,
        CourierId = shipment.CourierId,
        EstimatedDeliveryTime = shipment.EstimatedDeliveryTime,
        DeliveredAt = shipment.DeliveredAt,
        DeliveryAttemptsCount = shipment.DeliveryAttemptsCount,
        LastDeliveryFailureReason = shipment.LastDeliveryFailureReason,
        LastDeliveryFailureNotes = shipment.LastDeliveryFailureNotes,
        DeliveryProofPhotoUrl = shipment.DeliveryProofPhotoUrl,
        DestinationAddress = shipment.RecipientAddress != null
            ? $"{shipment.RecipientAddress.Street}, {shipment.RecipientAddress.Number} - {shipment.RecipientAddress.Neighborhood}, {shipment.RecipientAddress.City} - {shipment.RecipientAddress.State}"
            : null,
        RouteHistory = shipment.Waypoints.OrderBy(w => w.RecordedAt).Select(w => new WaypointResponse
        {
            Id = w.Id,
            ShipmentId = w.ShipmentId,
            Latitude = w.Latitude,
            Longitude = w.Longitude,
            Speed = w.Speed,
            Heading = w.Heading,
            RecordedAt = w.RecordedAt
        }).ToList(),
        CreatedAt = shipment.CreatedAt
    };

    private static DeliveryManifestResponse MapToDeliveryManifestResponse(DeliveryManifest manifest) => new()
    {
        Id = manifest.Id,
        ManifestNumber = manifest.ManifestNumber,
        CourierId = manifest.CourierId,
        Status = manifest.Status.ToString(),
        DispatchedAt = manifest.DispatchedAt,
        CompletedAt = manifest.CompletedAt,
        Notes = manifest.Notes,
        TotalStops = manifest.Stops.Count,
        CompletedStops = manifest.Stops.Count(s => s.IsCompleted),
        Stops = manifest.Stops.OrderBy(s => s.SequenceOrder).Select(s => new DeliveryManifestStopResponse
        {
            Id = s.Id,
            ShipmentId = s.ShipmentId,
            SequenceOrder = s.SequenceOrder,
            IsCompleted = s.IsCompleted,
            CompletedAt = s.CompletedAt
        }).ToList(),
        CreatedAt = manifest.CreatedAt
    };

    public static async Task<IReadOnlyList<ShipmentResponse>> Handle(
        ListShipmentsQuery query,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var dbQuery = context.Shipments
            .Include(s => s.Waypoints)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<ShipmentStatus>(query.Status, true, out var status))
        {
            dbQuery = dbQuery.Where(s => s.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.ToLower();
            dbQuery = dbQuery.Where(s => s.TrackingNumber.ToLower().Contains(search) || s.CarrierName.ToLower().Contains(search));
        }

        var shipments = await dbQuery
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken);

        return shipments.Select(MapToShipmentResponse).ToList();
    }

    public static async Task<IReadOnlyList<LogisticsHubResponse>> Handle(
        ListLogisticsHubsQuery query,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var dbQuery = context.LogisticsHubs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            dbQuery = dbQuery.Where(h => h.Type.ToLower() == query.Type.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            dbQuery = dbQuery.Where(h => h.Status.ToLower() == query.Status.ToLower());
        }

        var hubs = await dbQuery
            .OrderBy(h => h.Code)
            .ToListAsync(cancellationToken);

        return hubs.Select(MapToLogisticsHubResponse).ToList();
    }

    public static async Task<LogisticsHubResponse?> Handle(
        GetLogisticsHubByIdQuery query,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var hub = await context.LogisticsHubs
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == query.Id, cancellationToken);

        return hub is null ? null : MapToLogisticsHubResponse(hub);
    }

    public static async Task<LogisticsHubResponse> Handle(
        CreateLogisticsHubCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var r = command.Request;
        var hub = LogisticsHub.Create(
            r.Code,
            r.Name,
            r.Type,
            r.Street,
            r.Number,
            r.Neighborhood,
            r.City,
            r.State,
            r.PostalCode,
            r.Latitude,
            r.Longitude,
            r.CapacityUnits,
            r.CurrentInventoryUnits,
            r.TotalDockDoors,
            r.ActiveDockDoors,
            r.AssignedFleetCount,
            r.ThroughputPerHour,
            r.CoverageRadiusKm);

        await context.LogisticsHubs.AddAsync(hub, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return MapToLogisticsHubResponse(hub);
    }

    public static async Task<LogisticsHubResponse> Handle(
        UpdateLogisticsHubMetricsCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var hub = await context.LogisticsHubs
            .FirstOrDefaultAsync(h => h.Id == command.Id, cancellationToken);

        if (hub is null)
            throw new InvalidOperationException($"Logistics hub with id {command.Id} not found.");

        hub.UpdateMetrics(
            command.Request.CurrentInventoryUnits,
            command.Request.ActiveDockDoors,
            command.Request.AssignedFleetCount,
            command.Request.ThroughputPerHour,
            command.Request.Status);

        await context.SaveChangesAsync(cancellationToken);

        return MapToLogisticsHubResponse(hub);
    }

    public static async Task<LogisticsHubResponse?> Handle(
        UpdateLogisticsHubDetailsCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var hub = await context.LogisticsHubs
            .FirstOrDefaultAsync(h => h.Id == command.Id, cancellationToken);

        if (hub is null)
            return null;

        hub.UpdateDetails(
            command.Request.Name,
            command.Request.Type,
            command.Request.Street,
            command.Request.Number,
            command.Request.Neighborhood,
            command.Request.City,
            command.Request.State,
            command.Request.PostalCode,
            command.Request.CapacityUnits,
            command.Request.TotalDockDoors,
            command.Request.CoverageRadiusKm,
            command.Request.Status);

        await context.SaveChangesAsync(cancellationToken);

        return MapToLogisticsHubResponse(hub);
    }

    public static async Task<LogisticsHubResponse?> Handle(
        SetLogisticsHubStatusCommand command,
        IShippingContext context,
        CancellationToken cancellationToken)
    {
        var hub = await context.LogisticsHubs
            .FirstOrDefaultAsync(h => h.Id == command.Id, cancellationToken);

        if (hub is null)
            return null;

        hub.SetStatus(command.Status);
        await context.SaveChangesAsync(cancellationToken);

        return MapToLogisticsHubResponse(hub);
    }

    private static LogisticsHubResponse MapToLogisticsHubResponse(LogisticsHub hub) => new()
    {
        Id = hub.Id,
        Code = hub.Code,
        Name = hub.Name,
        Type = hub.Type,
        Status = hub.Status,
        Street = hub.Street,
        Number = hub.Number,
        Neighborhood = hub.Neighborhood,
        City = hub.City,
        State = hub.State,
        PostalCode = hub.PostalCode,
        Latitude = hub.Latitude,
        Longitude = hub.Longitude,
        CapacityUnits = hub.CapacityUnits,
        CurrentInventoryUnits = hub.CurrentInventoryUnits,
        TotalDockDoors = hub.TotalDockDoors,
        ActiveDockDoors = hub.ActiveDockDoors,
        AssignedFleetCount = hub.AssignedFleetCount,
        ThroughputPerHour = hub.ThroughputPerHour,
        CoverageRadiusKm = hub.CoverageRadiusKm,
        CreatedAt = hub.CreatedAt,
        UpdatedAt = hub.UpdatedAt
    };
}
