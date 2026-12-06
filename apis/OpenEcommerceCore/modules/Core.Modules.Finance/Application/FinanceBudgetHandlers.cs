using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Contracts.Http;
using Core.Modules.Finance.Domain.Contracts.Http.Models;
using Core.Modules.Finance.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Finance.Application;

public class GetBudgetQueryValidator : AbstractValidator<GetBudgetQuery>
{
    public GetBudgetQueryValidator()
    {
        RuleFor(x => x.Sector).NotEmpty().WithMessage("Sector is required.");
    }
}

public class FinanceBudgetHandlers : IGetBudgetQueryHandler
{
    private readonly IFinanceContext _context;

    public FinanceBudgetHandlers(IFinanceContext context)
    {
        _context = context;
    }

    public async Task<BudgetResponse> Handle(GetBudgetQuery request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var year = request.Year > 0 ? request.Year : now.Year;
        var month = request.Month > 0 ? request.Month : now.Month;

        var budget = await _context.Budgets
            .FirstOrDefaultAsync(b => b.Sector == request.Sector && b.Year == year && b.Month == month, cancellationToken);

        if (budget is null)
        {
            budget = Budget.Create(request.Sector, year, month, 100000m);
            _context.Budgets.Add(budget);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return new BudgetResponse
        {
            Id = budget.Id,
            Sector = budget.Sector,
            Year = budget.Year,
            Month = budget.Month,
            AllocatedAmount = budget.AllocatedAmount,
            SpentAmount = budget.SpentAmount,
            AvailableAmount = budget.AvailableAmount
        };
    }
}
