using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Invoicing.Application.Commands;
using Core.Modules.Invoicing.Application.Queries;
using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Entities;
using Core.Modules.Invoicing.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Invoicing.Application.Handlers;

public class TaxRateHandler
{
    private static readonly (string State, decimal Standard, decimal Interstate, decimal Fecp)[] DefaultBaselineRates =
    {
        ("SP", 18.0m, 12.0m, 0.0m),
        ("RJ", 20.0m, 12.0m, 2.0m),
        ("MG", 18.0m, 12.0m, 0.0m),
        ("PR", 19.5m, 12.0m, 0.0m),
        ("RS", 17.0m, 12.0m, 0.0m),
        ("SC", 17.0m, 12.0m, 0.0m),
        ("BA", 19.0m, 7.0m, 0.0m),
        ("PE", 18.0m, 7.0m, 0.0m),
        ("CE", 18.0m, 7.0m, 0.0m),
        ("DF", 18.0m, 7.0m, 0.0m),
        ("GO", 17.0m, 7.0m, 0.0m)
    };

    public static async Task<IReadOnlyList<StateTaxRateResponse>> Handle(
        SyncAnnualTaxRatesCommand command,
        IInvoicingContext context,
        CancellationToken cancellationToken)
    {
        const decimal standardPis = 1.65m;
        const decimal standardCofins = 7.60m;

        var existingRates = await context.StateTaxRates
            .Where(r => r.EffectiveYear == command.Year)
            .ToListAsync(cancellationToken);

        var existingMap = existingRates.ToDictionary(r => r.StateCode, StringComparer.OrdinalIgnoreCase);
        var resultList = new List<StateTaxRate>();

        foreach (var (state, standard, interstate, fecp) in DefaultBaselineRates)
        {
            if (existingMap.TryGetValue(state, out var existing))
            {
                existing.UpdateRates(standard, interstate, fecp, standardPis, standardCofins);
                resultList.Add(existing);
            }
            else
            {
                var newRate = StateTaxRate.Create(
                    state,
                    standard,
                    interstate,
                    fecp,
                    standardPis,
                    standardCofins,
                    command.Year);

                await context.StateTaxRates.AddAsync(newRate, cancellationToken);
                resultList.Add(newRate);
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        return resultList.Select(StateTaxRateResponse.FromEntity).ToList();
    }

    public static async Task<IReadOnlyList<StateTaxRateResponse>> Handle(
        GetStateTaxRatesQuery query,
        IInvoicingContext context,
        CancellationToken cancellationToken)
    {
        var targetYear = query.Year ?? DateTime.UtcNow.Year;

        var rates = await context.StateTaxRates
            .Where(r => r.EffectiveYear == targetYear)
            .OrderBy(r => r.StateCode)
            .ToListAsync(cancellationToken);

        return rates.Select(StateTaxRateResponse.FromEntity).ToList();
    }
}
