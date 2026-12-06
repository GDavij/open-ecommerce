using System;

namespace Core.Modules.Invoicing.Domain.Entities;

/// <summary>
/// Domain entity representing state-specific tax rates for a fiscal calendar year.
/// </summary>
public class StateTaxRate
{
    public Guid Id { get; private set; }
    public string StateCode { get; private set; } = string.Empty;
    public decimal StandardIcmsRate { get; private set; }
    public decimal InterstateRate { get; private set; }
    public decimal FecpRate { get; private set; }
    public decimal PisRate { get; private set; }
    public decimal CofinsRate { get; private set; }
    public int EffectiveYear { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private StateTaxRate() { }

    public static StateTaxRate Create(
        string stateCode,
        decimal standardIcmsRate,
        decimal interstateRate,
        decimal fecpRate,
        decimal pisRate,
        decimal cofinsRate,
        int effectiveYear)
    {
        return new StateTaxRate
        {
            Id = Guid.NewGuid(),
            StateCode = stateCode.Trim().ToUpperInvariant(),
            StandardIcmsRate = standardIcmsRate,
            InterstateRate = interstateRate,
            FecpRate = fecpRate,
            PisRate = pisRate,
            CofinsRate = cofinsRate,
            EffectiveYear = effectiveYear,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void UpdateRates(
        decimal standardIcmsRate,
        decimal interstateRate,
        decimal fecpRate,
        decimal pisRate,
        decimal cofinsRate)
    {
        StandardIcmsRate = standardIcmsRate;
        InterstateRate = interstateRate;
        FecpRate = fecpRate;
        PisRate = pisRate;
        CofinsRate = cofinsRate;
        UpdatedAt = DateTime.UtcNow;
    }
}
