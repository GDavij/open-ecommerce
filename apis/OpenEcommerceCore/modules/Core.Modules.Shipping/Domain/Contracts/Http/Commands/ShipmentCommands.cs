using System;
using System.Collections.Generic;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Enums;
using Core.Modules.Shipping.Domain.Contracts.Http.Models;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Commands;

public record DispatchShipmentCommand
{
    public Guid OrderId { get; init; }
    public string CarrierName { get; init; } = string.Empty;
    public Guid? CourierId { get; init; }
    public string Street { get; init; } = string.Empty;
    public string Number { get; init; } = string.Empty;
    public string? Complement { get; init; }
    public string Neighborhood { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public string PostalCode { get; init; } = string.Empty;
    public DateTime? EstimatedDeliveryTime { get; init; }
}

public record RecordWaypointCommand
{
    public Guid ShipmentId { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public double? Speed { get; init; }
    public double? Heading { get; init; }
}

public record DeliverShipmentCommand
{
    public Guid ShipmentId { get; init; }
    public string VerificationCode { get; init; } = string.Empty;
    public string? DeliveryNotes { get; init; }
    public string? ProofPhotoUrl { get; init; }
}

public record VerifyShipmentFiscalIntakeCommand
{
    public Guid ShipmentId { get; init; }
    public string DanfeDocumentContent { get; init; } = string.Empty;
    public string? ProviderName { get; init; } = "AwsTextract";
}

public record RecordDeliveryFailureCommand
{
    public Guid ShipmentId { get; init; }
    public DeliveryFailureReason? Reason { get; init; }
    public string? Notes { get; init; }
    public string? ProofPhotoUrl { get; init; }
}

public record CreateDeliveryManifestCommand
{
    public Guid CourierId { get; init; }
    public List<Guid> ShipmentIds { get; init; } = new();
    public string? Notes { get; init; }
}

public record DispatchDeliveryManifestCommand
{
    public Guid ManifestId { get; init; }
}

public record CompleteManifestStopCommand
{
    public Guid ManifestId { get; init; }
    public Guid ShipmentId { get; init; }
}
