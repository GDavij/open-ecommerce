namespace Core.Modules.Invoicing.Domain.Strategies;

public record TaxCalculationResult
{
    public decimal IcmsRate { get; init; }
    public decimal IcmsAmount { get; init; }
    public decimal PisRate { get; init; }
    public decimal PisAmount { get; init; }
    public decimal CofinsRate { get; init; }
    public decimal CofinsAmount { get; init; }
    public decimal DifalRate { get; init; }
    public decimal DifalAmount { get; init; }
    public decimal TotalTaxAmount => IcmsAmount + PisAmount + CofinsAmount + DifalAmount;
    public decimal EffectiveTaxRate { get; init; }
}

public interface IBrazilianStateTaxStrategy
{
    string StateCode { get; }
    bool CanHandle(string originState, string destinationState);
    TaxCalculationResult CalculateTaxes(string originState, string destinationState, decimal subtotal);
}
