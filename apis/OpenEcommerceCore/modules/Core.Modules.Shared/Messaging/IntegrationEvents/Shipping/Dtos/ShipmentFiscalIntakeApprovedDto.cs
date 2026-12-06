using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Shipping.Dtos;

public record ShipmentFiscalIntakeApprovedDto
{
    public Guid ShipmentId { get; init; }
    public Guid OrderId { get; init; }
    public string TrackingNumber { get; init; } = string.Empty;
    public string FiscalAccessKey { get; init; } = string.Empty;
    public string CarrierName { get; init; } = string.Empty;
    public decimal? ExtractedConfidence { get; init; }
    public string? Notes { get; init; }
    public DateTime VerifiedAt { get; init; }
}
