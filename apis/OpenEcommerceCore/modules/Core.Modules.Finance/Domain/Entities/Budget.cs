using System;
using Core.Modules.Finance.Domain.Exceptions;

namespace Core.Modules.Finance.Domain.Entities;

public class Budget
{
    public Guid Id { get; init; }
    public string Sector { get; private set; } = default!;
    public int Year { get; private set; }
    public int Month { get; private set; }
    public decimal AllocatedAmount { get; private set; }
    public decimal SpentAmount { get; private set; }
    public DateTime CreatedAt { get; init; }
    public DateTime LastUpdate { get; private set; }

    public decimal AvailableAmount => AllocatedAmount - SpentAmount;

    private Budget()
    {
    }

    public static Budget Create(string sector, int year, int month, decimal allocatedAmount)
    {
        if (string.IsNullOrWhiteSpace(sector))
            throw new InvalidFinanceOperationException("Budget sector cannot be empty.");
        if (allocatedAmount < 0)
            throw new InvalidFinanceOperationException("Budget allocation cannot be negative.");

        var now = DateTime.UtcNow;
        return new Budget
        {
            Id = Guid.NewGuid(),
            Sector = sector.Trim(),
            Year = year,
            Month = month,
            AllocatedAmount = allocatedAmount,
            SpentAmount = 0m,
            CreatedAt = now,
            LastUpdate = now
        };
    }

    public void AllocateSpend(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidFinanceOperationException("Spend amount must be greater than zero.");
        if (AvailableAmount < amount)
            throw new BudgetExceededException($"Budget exceeded for sector '{Sector}'. Available: {AvailableAmount}, Requested: {amount}.");

        SpentAmount += amount;
        LastUpdate = DateTime.UtcNow;
    }

    public void ReleaseSpend(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidFinanceOperationException("Release amount must be greater than zero.");

        SpentAmount = Math.Max(0m, SpentAmount - amount);
        LastUpdate = DateTime.UtcNow;
    }
}
