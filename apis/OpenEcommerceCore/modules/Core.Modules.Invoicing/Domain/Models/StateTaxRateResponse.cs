using System;
using Core.Modules.Invoicing.Domain.Entities;

namespace Core.Modules.Invoicing.Domain.Models;

public record StateTaxRateResponse(
    Guid Id,
    string StateCode,
    decimal StandardIcmsRate,
    decimal InterstateRate,
    decimal FecpRate,
    decimal PisRate,
    decimal CofinsRate,
    int EffectiveYear,
    DateTime UpdatedAt
)
{
    public static StateTaxRateResponse FromEntity(StateTaxRate rate)
    {
        return new StateTaxRateResponse(
            rate.Id,
            rate.StateCode,
            rate.StandardIcmsRate,
            rate.InterstateRate,
            rate.FecpRate,
            rate.PisRate,
            rate.CofinsRate,
            rate.EffectiveYear,
            rate.UpdatedAt
        );
    }
}
