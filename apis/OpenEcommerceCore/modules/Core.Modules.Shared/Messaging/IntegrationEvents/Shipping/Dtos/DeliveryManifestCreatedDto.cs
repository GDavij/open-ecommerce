using System;
using System.Collections.Generic;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

public record DeliveryManifestCreatedDto
{
    public Guid ManifestId { get; init; }
    public string ManifestNumber { get; init; } = string.Empty;
    public Guid CourierId { get; init; }
    public int TotalStops { get; init; }
    public IReadOnlyList<Guid> ShipmentIds { get; init; } = Array.Empty<Guid>();
    public DateTime CreatedAt { get; init; }
}
