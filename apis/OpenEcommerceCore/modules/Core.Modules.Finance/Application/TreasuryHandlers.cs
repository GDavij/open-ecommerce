using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Entities;
using Core.Modules.Finance.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Finance.Application;

public record GetTreasuryProjectionQuery;

public record DailyTreasuryMovement(string Date, decimal InflowAmount, string InflowDescription, decimal OutflowAmount, string OutflowDescription, decimal NetDay, decimal CumulativeBalance);

public record TreasuryProjectionResponse(
    decimal Projected30DayInflow,
    decimal Projected30DayOutflow,
    decimal NetCashFlow,
    int CashRunwayDays,
    decimal LiquidityRatio,
    IReadOnlyList<DailyTreasuryMovement> DailyEntries);

public record ListTaxGuidesQuery;

public record TaxGuideResponse(
    Guid Id,
    string GuideCode,
    string TaxType,
    string Description,
    string CompetenceMonth,
    DateTime DueDate,
    decimal Amount,
    string Status,
    string? AuthProtocol);

public record OpenTaxGuideCommand(string TaxType, string Description, decimal Amount, DateTime? DueDate);

public record SettleTaxGuideCommand(Guid GuideId);

public class TreasuryHandlers
{
    private readonly IFinanceContext _context;

    public TreasuryHandlers(IFinanceContext context)
    {
        _context = context;
    }

    public async Task<TreasuryProjectionResponse> Handle(GetTreasuryProjectionQuery query, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var horizon = today.AddDays(30);
        var available = await _context.Budgets.SumAsync(b => b.AllocatedAmount - b.SpentAmount, cancellationToken);
        if (available < 0)
            available = 0;

        var invoices = await _context.VendorInvoices
            .Where(i => (i.Status == InvoiceStatus.Pending || i.Status == InvoiceStatus.Overdue) && i.DueDate >= today && i.DueDate < horizon)
            .OrderBy(i => i.DueDate)
            .ToListAsync(cancellationToken);

        var outflow = invoices.Sum(i => i.Amount);
        var entries = new List<DailyTreasuryMovement>();
        decimal running = available;
        if (available > 0)
        {
            entries.Add(new DailyTreasuryMovement(today.ToString("yyyy-MM-dd"), available, "Remaining departmental budget", 0, string.Empty, available, available));
        }

        foreach (var invoice in invoices)
        {
            running -= invoice.Amount;
            entries.Add(new DailyTreasuryMovement(
                invoice.DueDate.ToString("yyyy-MM-dd"),
                0,
                string.Empty,
                invoice.Amount,
                invoice.SupplierName,
                -invoice.Amount,
                running));
        }

        var runway = outflow <= 0 ? 0 : (int)Math.Min(30, Math.Round(available / outflow * 30m, MidpointRounding.AwayFromZero));
        var ratio = outflow <= 0 ? (available > 0 ? 1m : 0m) : Math.Round(available / outflow, 4, MidpointRounding.AwayFromZero);
        return new TreasuryProjectionResponse(available, outflow, available - outflow, runway, ratio, entries);
    }

    public async Task<IReadOnlyList<TaxGuideResponse>> Handle(ListTaxGuidesQuery query, CancellationToken cancellationToken)
    {
        var guides = await _context.TaxSettlementGuides.AsNoTracking().OrderBy(g => g.DueDate).ToListAsync(cancellationToken);
        return guides.Select(Map).ToList();
    }

    public async Task<TaxGuideResponse> Handle(OpenTaxGuideCommand command, CancellationToken cancellationToken)
    {
        var due = command.DueDate ?? DateTime.UtcNow.Date.AddDays(20);
        var guide = TaxSettlementGuide.Open(command.TaxType, command.Description, command.Amount, due);
        await _context.TaxSettlementGuides.AddAsync(guide, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return Map(guide);
    }

    public async Task<TaxGuideResponse?> Handle(SettleTaxGuideCommand command, CancellationToken cancellationToken)
    {
        var guide = await _context.TaxSettlementGuides.FirstOrDefaultAsync(g => g.Id == command.GuideId, cancellationToken);
        if (guide == null || guide.Status == "PAID")
            return guide == null ? null : Map(guide);

        guide.MarkPaid();
        await _context.SaveChangesAsync(cancellationToken);
        return Map(guide);
    }

    private static TaxGuideResponse Map(TaxSettlementGuide guide) => new(
        guide.Id,
        guide.GuideCode,
        guide.TaxType,
        guide.Description,
        guide.CompetenceMonth,
        guide.DueDate,
        guide.Amount,
        guide.Status,
        guide.AuthProtocol ?? string.Empty);
}
