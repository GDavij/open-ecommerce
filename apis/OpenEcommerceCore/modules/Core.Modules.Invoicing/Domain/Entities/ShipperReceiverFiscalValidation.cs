using System;

namespace Core.Modules.Invoicing.Domain.Entities;

public class ShipperReceiverFiscalValidation
{
    public Guid Id { get; private set; }
    public string ShipperTaxId { get; private set; } = string.Empty;
    public string ReceiverTaxId { get; private set; } = string.Empty;
    public string OriginState { get; private set; } = string.Empty;
    public string DestinationState { get; private set; } = string.Empty;
    public decimal DeclaredValue { get; private set; }
    public decimal ConsistencyScore { get; private set; }
    public string RiskLevel { get; private set; } = string.Empty;
    public string RecommendedCfop { get; private set; } = string.Empty;
    public string DiscrepancyFlags { get; private set; } = string.Empty;
    public string? SimulatedAccessKey { get; private set; }
    public bool IsValid { get; private set; }
    public DateTime ValidatedAt { get; private set; }

    private ShipperReceiverFiscalValidation() { }

    public static ShipperReceiverFiscalValidation Create(
        string shipperTaxId,
        string receiverTaxId,
        string originState,
        string destinationState,
        decimal declaredValue,
        decimal consistencyScore,
        string riskLevel,
        string recommendedCfop,
        string discrepancyFlags,
        string? simulatedAccessKey,
        bool isValid)
    {
        return new ShipperReceiverFiscalValidation
        {
            Id = Guid.NewGuid(),
            ShipperTaxId = shipperTaxId,
            ReceiverTaxId = receiverTaxId,
            OriginState = originState.ToUpperInvariant(),
            DestinationState = destinationState.ToUpperInvariant(),
            DeclaredValue = declaredValue,
            ConsistencyScore = consistencyScore,
            RiskLevel = riskLevel,
            RecommendedCfop = recommendedCfop,
            DiscrepancyFlags = discrepancyFlags,
            SimulatedAccessKey = simulatedAccessKey,
            IsValid = isValid,
            ValidatedAt = DateTime.UtcNow
        };
    }
}
