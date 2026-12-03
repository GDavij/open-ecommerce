using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

/// <summary>
/// Data transfer object carrying shipment delivered event data.
/// </summary>
public record ShipmentDeliveredDto
{
    public Guid ShipmentId { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public DateTime DeliveredAt { get; init; }
}
