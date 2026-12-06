namespace Core.Modules.Invoicing.Domain.Entities;

public record TaxBreakdown
{
    public decimal IcmsTotal { get; init; }
    public decimal PisTotal { get; init; }
    public decimal CofinsTotal { get; init; }
    public decimal DifalTotal { get; init; }
    public decimal TotalTaxes => IcmsTotal + PisTotal + CofinsTotal + DifalTotal;
    public decimal EffectiveRate { get; init; }
}
