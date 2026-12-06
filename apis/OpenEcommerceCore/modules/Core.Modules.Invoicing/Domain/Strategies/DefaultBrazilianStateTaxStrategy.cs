using System;
using System.Collections.Generic;

namespace Core.Modules.Invoicing.Domain.Strategies;

public class DefaultBrazilianStateTaxStrategy : IBrazilianStateTaxStrategy
{
    public string StateCode => "DEFAULT";

    // Estados do Norte, Nordeste, Centro-Oeste e Espírito Santo (Alíquota interestadual saindo de SP/Sul/Sudeste é 7%)
    private static readonly HashSet<string> SevenPercentInterstateStates = new(StringComparer.OrdinalIgnoreCase)
    {
        "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
        "MT", "MS", "PA", "PB", "PE", "PI", "RN", "RO", "RR", "SE", "TO"
    };

    public bool CanHandle(string originState, string destinationState)
    {
        return true; // Fallback strategy
    }

    public TaxCalculationResult CalculateTaxes(string originState, string destinationState, decimal subtotal)
    {
        const decimal destinationStandardRate = 17.0m;
        const decimal pisRate = 1.65m;
        const decimal cofinsRate = 7.60m;

        decimal icmsRate;
        decimal difalRate = 0m;

        if (string.Equals(originState, destinationState, StringComparison.OrdinalIgnoreCase))
        {
            icmsRate = destinationStandardRate;
        }
        else
        {
            // Se o destino for Norte/Nordeste/Centro-Oeste/ES, a alíquota interestadual é 7%, senão 12%
            icmsRate = SevenPercentInterstateStates.Contains(destinationState) ? 7.0m : 12.0m;
            difalRate = Math.Max(0m, destinationStandardRate - icmsRate);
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
