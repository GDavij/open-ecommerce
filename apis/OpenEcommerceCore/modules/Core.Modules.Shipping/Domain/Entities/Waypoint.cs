using System;

namespace Core.Modules.Shipping.Domain.Entities;

public class Waypoint
{
    public Guid Id { get; private set; }
    public Guid ShipmentId { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public double? Speed { get; private set; }
    public double? Heading { get; private set; }
    public DateTime RecordedAt { get; private set; }

    private Waypoint() { }

    public static Waypoint Create(
        Guid shipmentId,
        double latitude,
        double longitude,
        double? speed = null,
        double? heading = null,
        DateTime? recordedAt = null)
    {
        return new Waypoint
        {
            Id = Guid.NewGuid(),
            ShipmentId = shipmentId,
            Latitude = latitude,
            Longitude = longitude,
            Speed = speed,
            Heading = heading,
            RecordedAt = recordedAt ?? DateTime.UtcNow
        };
    }
}
