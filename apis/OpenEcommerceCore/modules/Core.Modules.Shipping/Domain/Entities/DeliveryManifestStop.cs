using System;

namespace Core.Modules.Shipping.Domain.Entities;

public class DeliveryManifestStop
{
    public Guid Id { get; private set; }
    public Guid ManifestId { get; private set; }
    public Guid ShipmentId { get; private set; }
    public int SequenceOrder { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private DeliveryManifestStop() { }

    public static DeliveryManifestStop Create(Guid manifestId, Guid shipmentId, int sequenceOrder)
    {
        return new DeliveryManifestStop
        {
            Id = Guid.NewGuid(),
            ManifestId = manifestId,
            ShipmentId = shipmentId,
            SequenceOrder = sequenceOrder,
            IsCompleted = false
        };
    }

    public void MarkCompleted()
    {
        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
    }
}
