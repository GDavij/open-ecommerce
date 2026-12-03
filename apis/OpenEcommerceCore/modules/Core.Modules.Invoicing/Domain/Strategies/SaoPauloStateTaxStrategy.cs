using System;

namespace Core.Modules.Invoicing.Domain.Strategies;

public class SaoPauloStateTaxStrategy : IBrazilianStateTaxStrategy
{
    public string StateCode => "SP";

    public bool CanHandle(string originState, string destinationState)
    {
        return string.Equals(destinationState, "SP", StringComparison.OrdinalIgnoreCase);
    }

    public TaxCalculationResult CalculateTaxes(string originState, string destinationState, decimal subtotal)
    {
        // Operação interna dentro de SP: Alíquota padrão ICMS 18%, PIS 1.65%, COFINS 7.60%
        const decimal icmsRate = 18.0m;
        const decimal pisRate = 1.65m;
        const decimal cofinsRate = 7.60m;

        var icmsAmount = Math.Round(subtotal * (icmsRate / 100m), 2);
        var pisAmount = Math.Round(subtotal * (pisRate / 100m), 2);
        var cofinsAmount = Math.Round(subtotal * (cofinsRate / 100m), 2);

        return new TaxCalculationResult
        {
            IcmsRate = icmsRate,
            IcmsAmount = icmsAmount,
            PisRate = pisRate,
            PisAmount = pisAmount,
            CofinsRate = cofinsRate,
            CofinsAmount = cofinsAmount,
            DifalRate = 0m,
            DifalAmount = 0m
        };
    }
}
