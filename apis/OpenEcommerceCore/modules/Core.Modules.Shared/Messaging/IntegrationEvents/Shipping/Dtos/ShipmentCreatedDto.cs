using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

/// <summary>
/// Data transfer object carrying shipment creation event data.
/// </summary>
public record ShipmentCreatedDto
{
    public Guid ShipmentId { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public string CarrierName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}
