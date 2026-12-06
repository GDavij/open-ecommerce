using System;
using System.Collections.Generic;

namespace Core.Modules.Shipping.Domain.Contracts.Http.Models;

public record ShipmentResponse
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public string DeliveryVerificationCode { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? FiscalAccessKey { get; init; }
    public string FiscalIntakeStatus { get; init; } = string.Empty;
    public string CarrierName { get; init; } = string.Empty;
    public Guid? CourierId { get; init; }
    public DateTime? EstimatedDeliveryTime { get; init; }
    public DateTime? DeliveredAt { get; init; }
    public int DeliveryAttemptsCount { get; init; }
    public string? LastDeliveryFailureReason { get; init; }
    public string? LastDeliveryFailureNotes { get; init; }
    public string? DeliveryProofPhotoUrl { get; init; }
    public string? DestinationAddress { get; init; }
    public IReadOnlyList<WaypointResponse> RouteHistory { get; init; } = Array.Empty<WaypointResponse>();
    public DateTime CreatedAt { get; init; }
}

public record WaypointResponse
{
    public Guid Id { get; init; }
    public Guid ShipmentId { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public double? Speed { get; init; }
    public double? Heading { get; init; }
    public DateTime RecordedAt { get; init; }
}

public record ShipmentTrackingResponse
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public string DeliveryVerificationCode { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? FiscalAccessKey { get; init; }
    public string FiscalIntakeStatus { get; init; } = string.Empty;
    public string CarrierName { get; init; } = string.Empty;
    public DateTime? EstimatedDeliveryTime { get; init; }
    public WaypointResponse? LastKnownLocation { get; init; }
    public List<WaypointResponse> RouteHistory { get; init; } = new();
}

public record FiscalIntakeResponse
{
    public Guid ShipmentId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public string? FiscalAccessKey { get; init; }
    public string FiscalIntakeStatus { get; init; } = string.Empty;
    public bool IsApproved { get; init; }
    public string? Notes { get; init; }
    public decimal? ExtractedConfidence { get; init; }
    public DateTime? VerifiedAt { get; init; }
}

public record DeliveryManifestStopResponse
{
    public Guid Id { get; init; }
    public Guid ShipmentId { get; init; }
    public int SequenceOrder { get; init; }
    public bool IsCompleted { get; init; }
    public DateTime? CompletedAt { get; init; }
}

public record DeliveryManifestResponse
{
    public Guid Id { get; init; }
    public string ManifestNumber { get; init; } = string.Empty;
    public Guid CourierId { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime? DispatchedAt { get; init; }
    public DateTime? CompletedAt { get; init; }
    public string? Notes { get; init; }
    public int TotalStops { get; init; }
    public int CompletedStops { get; init; }
    public List<DeliveryManifestStopResponse> Stops { get; init; } = new();
    public DateTime CreatedAt { get; init; }
}
