using System;
using System.Collections.Generic;
using System.Linq;
using Core.Modules.Shipping.Domain.Enums;

namespace Core.Modules.Shipping.Domain.Entities;

public class DeliveryManifest
{
    private readonly List<DeliveryManifestStop> _stops = new();

    public Guid Id { get; private set; }
    public string ManifestNumber { get; private set; } = string.Empty;
    public Guid CourierId { get; private set; }
    public DeliveryManifestStatus Status { get; private set; }
    public DateTime? DispatchedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<DeliveryManifestStop> Stops => _stops.AsReadOnly();

    private DeliveryManifest() { }

    public static DeliveryManifest Create(Guid courierId, string? customManifestNumber = null, string? notes = null)
    {
        var now = DateTime.UtcNow;
        var number = customManifestNumber ?? $"MAN-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        return new DeliveryManifest
        {
            Id = Guid.NewGuid(),
            ManifestNumber = number,
            CourierId = courierId,
            Status = DeliveryManifestStatus.Draft,
            Notes = notes,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    public DeliveryManifestStop AddStop(Guid shipmentId, int? sequenceOrder = null)
    {
        if (Status != DeliveryManifestStatus.Draft)
            throw new InvalidOperationException($"Cannot add stops to manifest in status {Status}.");

        if (_stops.Any(s => s.ShipmentId == shipmentId))
            throw new InvalidOperationException($"Shipment {shipmentId} is already part of this manifest.");

        var order = sequenceOrder ?? (_stops.Count + 1);
        var stop = DeliveryManifestStop.Create(Id, shipmentId, order);
        _stops.Add(stop);
        UpdatedAt = DateTime.UtcNow;
        return stop;
    }

    public void RemoveStop(Guid shipmentId)
    {
        if (Status != DeliveryManifestStatus.Draft)
            throw new InvalidOperationException($"Cannot remove stops from manifest in status {Status}.");

        var stop = _stops.FirstOrDefault(s => s.ShipmentId == shipmentId);
        if (stop != null)
        {
            _stops.Remove(stop);
            UpdatedAt = DateTime.UtcNow;
        }
    }

    public void Dispatch()
    {
        if (Status != DeliveryManifestStatus.Draft)
            throw new InvalidOperationException($"Cannot dispatch manifest in status {Status}.");

        if (_stops.Count == 0)
            throw new InvalidOperationException("Cannot dispatch a delivery manifest with zero stops.");

        Status = DeliveryManifestStatus.Dispatched;
        DispatchedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CompleteStop(Guid shipmentId)
    {
        if (Status != DeliveryManifestStatus.Dispatched)
            throw new InvalidOperationException($"Cannot complete stop when manifest is in status {Status}.");

        var stop = _stops.FirstOrDefault(s => s.ShipmentId == shipmentId);
        if (stop == null)
            throw new InvalidOperationException($"Shipment {shipmentId} is not part of this manifest.");

        stop.MarkCompleted();
        UpdatedAt = DateTime.UtcNow;

        if (_stops.All(s => s.IsCompleted))
        {
            Status = DeliveryManifestStatus.Completed;
            CompletedAt = DateTime.UtcNow;
        }
    }

    public void Cancel(string reason)
    {
        if (Status == DeliveryManifestStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed delivery manifest.");

        Status = DeliveryManifestStatus.Cancelled;
        Notes = reason;
        UpdatedAt = DateTime.UtcNow;
    }
}
