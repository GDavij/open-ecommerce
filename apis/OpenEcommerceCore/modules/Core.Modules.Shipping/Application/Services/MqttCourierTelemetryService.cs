using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;
using Core.Modules.Shipping.Domain.Contracts.Services;
using Core.Modules.Shipping.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Core.Modules.Shipping.Application.Services;

/// <summary>
/// Handles telemetry data ingested via lightweight MQTT packets from mobile couriers.
/// Bypasses HTTP overhead while maintaining domain aggregate consistency and real-time SSE/SignalR broadcasting.
/// </summary>
public sealed class MqttCourierTelemetryService : IMqttCourierTelemetryService
{
    private readonly IShippingContext _context;
    private readonly ITrackingBroadcastService _broadcastService;
    private readonly ILogger<MqttCourierTelemetryService> _logger;

    public MqttCourierTelemetryService(
        IShippingContext context,
        ITrackingBroadcastService broadcastService,
        ILogger<MqttCourierTelemetryService> logger)
    {
        _context = context;
        _broadcastService = broadcastService;
        _logger = logger;
    }

    public async Task<WaypointResponse> ProcessMqttTelemetryAsync(
        Guid shipmentId,
        double latitude,
        double longitude,
        double? speed,
        double? heading,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Processing MQTT telemetry for shipment {ShipmentId} ({Lat}, {Lng})",
            shipmentId, latitude, longitude);

        var shipment = await _context.Shipments
            .FirstOrDefaultAsync(s => s.Id == shipmentId, cancellationToken);

        if (shipment is null)
            throw new InvalidOperationException($"Shipment with id {shipmentId} not found.");

        if (shipment.Status == ShipmentStatus.Dispatched)
        {
            shipment.MarkInTransit();
        }

        var waypoint = shipment.AddWaypoint(latitude, longitude, speed, heading);
        AddedAggregate.Track(_context, waypoint);
        await _context.SaveChangesAsync(cancellationToken);

        await _broadcastService.BroadcastLocationUpdateAsync(
            shipment.TrackingNumber,
            latitude,
            longitude,
            speed,
            heading,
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
}
