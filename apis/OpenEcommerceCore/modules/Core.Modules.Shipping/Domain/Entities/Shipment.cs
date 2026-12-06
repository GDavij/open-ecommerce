using System;
using System.Collections.Generic;
using Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Enums;
using Core.Modules.Shipping.Domain.Enums;

namespace Core.Modules.Shipping.Domain.Entities;

public class Shipment
{
    private readonly List<Waypoint> _waypoints = new();

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public string TrackingNumber { get; private set; } = string.Empty;
    public string DeliveryVerificationCode { get; private set; } = string.Empty;
    public ShipmentStatus Status { get; private set; }
    public string CarrierName { get; private set; } = string.Empty;
    public Guid? CourierId { get; private set; }
    public RecipientAddress RecipientAddress { get; private set; } = null!;
    public string? FiscalAccessKey { get; private set; }
    public FiscalIntakeStatus FiscalIntakeStatus { get; private set; } = FiscalIntakeStatus.Pending;
    public string? FiscalIntakeNotes { get; private set; }
    public DateTime? FiscalIntakeVerifiedAt { get; private set; }
    public DateTime? EstimatedDeliveryTime { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public string? DeliveryNotes { get; private set; }
    public int DeliveryAttemptsCount { get; private set; }
    public string? LastDeliveryFailureReason { get; private set; }
    public string? LastDeliveryFailureNotes { get; private set; }
    public string? DeliveryProofPhotoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<Waypoint> Waypoints => _waypoints.AsReadOnly();

    private Shipment() { }

    public static Shipment Create(
        Guid orderId,
        string carrierName,
        RecipientAddress recipientAddress,
        string? customTrackingNumber = null,
        DateTime? estimatedDelivery = null,
        string? customVerificationCode = null)
    {
        var tracking = customTrackingNumber ?? GenerateTrackingNumber();
        var verificationCode = customVerificationCode ?? Random.Shared.Next(100000, 999999).ToString("D6");
        var now = DateTime.UtcNow;

        return new Shipment
        {
            Id = Guid.NewGuid(),
            OrderId = orderId,
            TrackingNumber = tracking,
            DeliveryVerificationCode = verificationCode,
            Status = ShipmentStatus.Preparing,
            FiscalIntakeStatus = FiscalIntakeStatus.Pending,
            CarrierName = carrierName,
            RecipientAddress = recipientAddress,
            EstimatedDeliveryTime = NormalizeEta(estimatedDelivery),
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    private static DateTime? NormalizeEta(DateTime? value)
    {
        if (!value.HasValue) return null;
        // Offset-free API values follow the UTC timestamp convention.
        return value.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
            : value.Value.ToUniversalTime();
    }

    public void ApproveFiscalIntake(string accessKey, string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(accessKey) || accessKey.Length != 44)
            throw new ArgumentException("Valid 44-digit NF-e Access Key required to approve fiscal intake.", nameof(accessKey));

        FiscalAccessKey = accessKey.Trim();
        FiscalIntakeStatus = FiscalIntakeStatus.Verified;
        FiscalIntakeNotes = notes;
        FiscalIntakeVerifiedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RejectFiscalIntake(string reason)
    {
        FiscalIntakeStatus = FiscalIntakeStatus.FiscalHold;
        FiscalIntakeNotes = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Dispatch(Guid? courierId = null, DateTime? estimatedDelivery = null)
    {
        if (Status != ShipmentStatus.Preparing)
            throw new InvalidOperationException($"Cannot dispatch shipment in status {Status}.");

        if (FiscalIntakeStatus == FiscalIntakeStatus.FiscalHold)
            throw new InvalidOperationException("Cannot dispatch shipment while under FiscalHold. Resolve fiscal discrepancies first.");

        CourierId = courierId;
        if (estimatedDelivery.HasValue)
            EstimatedDeliveryTime = NormalizeEta(estimatedDelivery);

        Status = ShipmentStatus.Dispatched;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkInTransit()
    {
        Status = ShipmentStatus.InTransit;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkOutForDelivery()
    {
        Status = ShipmentStatus.OutForDelivery;
        UpdatedAt = DateTime.UtcNow;
    }

    public Waypoint AddWaypoint(double latitude, double longitude, double? speed = null, double? heading = null)
    {
        var waypoint = Waypoint.Create(Id, latitude, longitude, speed, heading);
        _waypoints.Add(waypoint);
        UpdatedAt = DateTime.UtcNow;
        return waypoint;
    }

    public void Deliver(string verificationCode, string? notes = null, string? proofPhotoUrl = null)
    {
        if (string.IsNullOrWhiteSpace(verificationCode) || !string.Equals(DeliveryVerificationCode, verificationCode.Trim(), StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid delivery verification code. Courier must provide the client confirmation PIN.");

        Status = ShipmentStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        DeliveryNotes = notes;
        DeliveryProofPhotoUrl = proofPhotoUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RecordDeliveryAttemptFailed(DeliveryFailureReason reason, string? notes = null, string? proofPhotoUrl = null)
    {
        if (Status == ShipmentStatus.Delivered)
            throw new InvalidOperationException("Cannot record delivery failure for already delivered shipment.");

        if (Status == ShipmentStatus.ReturnedToSender)
            throw new InvalidOperationException("Cannot record delivery failure for shipment already returned to sender.");

        DeliveryAttemptsCount++;
        LastDeliveryFailureReason = reason.ToString();
        LastDeliveryFailureNotes = notes;
        DeliveryProofPhotoUrl = proofPhotoUrl;

        // Standard logistics SLA: 3 failed attempts or immediate rejection/severe damage triggers return to sender
        if (DeliveryAttemptsCount >= 3 || reason == DeliveryFailureReason.RecipientRefused || reason == DeliveryFailureReason.DamagedPackage)
        {
            Status = ShipmentStatus.ReturnedToSender;
        }
        else
        {
            Status = ShipmentStatus.DeliveryAttemptFailed;
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkFailed(string reason)
    {
        Status = ShipmentStatus.Failed;
        DeliveryNotes = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    private static string GenerateTrackingNumber()
    {
        var randomHex = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
        return $"OE-BR-{randomHex}";
    }
}
