using System;

namespace Core.Modules.Invoicing.Domain.Strategies;

public class MinasGeraisStateTaxStrategy : IBrazilianStateTaxStrategy
{
    public string StateCode => "MG";

    public bool CanHandle(string originState, string destinationState)
    {
        return string.Equals(destinationState, "MG", StringComparison.OrdinalIgnoreCase);
    }

    public TaxCalculationResult CalculateTaxes(string originState, string destinationState, decimal subtotal)
    {
        const decimal destinationInternalRate = 18.0m;
        const decimal pisRate = 1.65m;
        const decimal cofinsRate = 7.60m;

        decimal icmsRate;
        decimal difalRate = 0m;

        if (string.Equals(originState, "MG", StringComparison.OrdinalIgnoreCase))
        {
            icmsRate = destinationInternalRate;
        }
        else
        {
            icmsRate = 12.0m;
            difalRate = destinationInternalRate - icmsRate;
        }

        var icmsAmount = Math.Round(subtotal * (icmsRate / 100m), 2);
        var difalAmount = Math.Round(subtotal * (difalRate / 100m), 2);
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
            DifalRate = difalRate,
            DifalAmount = difalAmount
        };
    }
}
