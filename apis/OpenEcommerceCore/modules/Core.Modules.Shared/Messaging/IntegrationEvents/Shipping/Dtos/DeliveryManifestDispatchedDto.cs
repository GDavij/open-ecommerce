using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

public record DeliveryManifestDispatchedDto
{
    public Guid ManifestId { get; init; }
    public string ManifestNumber { get; init; } = string.Empty;
    public Guid CourierId { get; init; }
    public int TotalStops { get; init; }
    public DateTime DispatchedAt { get; init; }
}
