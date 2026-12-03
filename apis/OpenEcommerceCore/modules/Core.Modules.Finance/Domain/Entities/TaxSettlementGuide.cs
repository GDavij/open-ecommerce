using System;

namespace Core.Modules.Finance.Domain.Entities;

public class TaxSettlementGuide
{
    public Guid Id { get; init; }
    public string GuideCode { get; private set; } = string.Empty;
    public string TaxType { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string CompetenceMonth { get; private set; } = string.Empty;
    public DateTime DueDate { get; private set; }
    public decimal Amount { get; private set; }
    public string Status { get; private set; } = "OPEN";
    public string? AuthProtocol { get; private set; }
    public DateTime CreatedAt { get; init; }

    private TaxSettlementGuide()
    {
    }

    public static TaxSettlementGuide Open(string taxType, string description, decimal amount, DateTime dueDate)
    {
        var now = DateTime.UtcNow;
        return new TaxSettlementGuide
        {
            Id = Guid.NewGuid(),
            GuideCode = $"GUIDE-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            TaxType = string.IsNullOrWhiteSpace(taxType) ? "GNRE_DIFAL" : taxType.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? "Tax settlement guide" : description.Trim(),
            CompetenceMonth = now.ToString("MM/yyyy"),
            DueDate = dueDate,
            Amount = amount < 0 ? 0 : amount,
            Status = "OPEN",
            CreatedAt = now
        };
    }

    public void MarkPaid()
    {
        Status = "PAID";
        AuthProtocol = $"ledger-{Id:N}"[..19];
    }
}
