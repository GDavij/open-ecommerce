using System;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Queries;

public record GetShipmentTrackingQuery
{
    public string? TrackingNumber { get; init; }
    public Guid? ShipmentId { get; init; }
}
