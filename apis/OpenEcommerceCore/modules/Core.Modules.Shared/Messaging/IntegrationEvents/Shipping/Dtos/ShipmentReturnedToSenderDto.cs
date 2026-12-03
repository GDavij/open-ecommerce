using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

public record ShipmentReturnedToSenderDto
{
    public Guid ShipmentId { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public int TotalAttempts { get; init; }
    public DateTime ReturnedAt { get; init; }
}
