using System;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.Invoicing.Dtos;

/// <summary>
/// Data transfer object carrying shipper-receiver cross-validation telemetry.
/// </summary>
public record ShipperReceiverFiscalValidatedDto
{
    public Guid ValidationId { get; init; }
    public string ShipperTaxId { get; init; } = string.Empty;
    public string ReceiverTaxId { get; init; } = string.Empty;
    public string OriginState { get; init; } = string.Empty;
    public string DestinationState { get; init; } = string.Empty;
    public decimal DeclaredValue { get; init; }
    public decimal ConsistencyScore { get; init; }
    public string RiskLevel { get; init; } = string.Empty;
    public string RecommendedCfop { get; init; } = string.Empty;
    public bool IsValid { get; init; }
    public DateTime ValidatedAt { get; init; }
}
