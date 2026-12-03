namespace Core.Modules.Invoicing.Domain.Models;

public record TaxBreakdownResponse(
    decimal IcmsTotal,
    decimal PisTotal,
    decimal CofinsTotal,
    decimal DifalTotal,
    decimal TotalTaxes,
    decimal EffectiveRate
);
