using System;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Enums;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

public record ShipmentDeliveryFailedDto
{
    public Guid ShipmentId { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public DeliveryFailureReason Reason { get; init; }
    public int AttemptNumber { get; init; }
    public string? Notes { get; init; }
    public string? ProofPhotoUrl { get; init; }
    public DateTime AttemptedAt { get; init; }
}
