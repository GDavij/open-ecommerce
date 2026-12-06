using System;
using System.Collections.Generic;
using System.Linq;
using Core.Modules.Invoicing.Domain.Contracts.Services;
using Core.Modules.Invoicing.Domain.Strategies;

namespace Core.Modules.Invoicing.Application.Services;

/// <summary>
/// Service responsible for orchestrating Brazilian tax calculation using state-specific strategies.
/// </summary>
public sealed class BrazilianTaxCalculationService : IBrazilianTaxCalculationService
{
    private readonly IEnumerable<IBrazilianStateTaxStrategy> _strategies;

    public BrazilianTaxCalculationService(IEnumerable<IBrazilianStateTaxStrategy> strategies)
    {
        _strategies = strategies;
    }

    public TaxCalculationResult Calculate(string originState, string destinationState, decimal subtotal)
    {
        var normalizedOrigin = (originState ?? "SP").Trim().ToUpperInvariant();
        var normalizedDest = (destinationState ?? "SP").Trim().ToUpperInvariant();

        var strategy = _strategies.FirstOrDefault(s => s.CanHandle(normalizedOrigin, normalizedDest))
                       ?? _strategies.FirstOrDefault(s => s is DefaultBrazilianStateTaxStrategy)
                       ?? new DefaultBrazilianStateTaxStrategy();

        var result = strategy.CalculateTaxes(normalizedOrigin, normalizedDest, subtotal);

        var effectiveRate = subtotal > 0
            ? Math.Round((result.TotalTaxAmount / subtotal) * 100m, 2)
            : 0m;

        return result with { EffectiveTaxRate = effectiveRate };
    }
}
