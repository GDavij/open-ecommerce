using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Contracts.Http.Queries.SearchCustomers;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shared.Domain.Extensions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Core.Modules.Shared.Infrastructure.Extensions;

namespace Core.Modules.Customers.Application.Queries.SearchCustomers;

public class SearchCustomersQueryValidator : AbstractValidator<SearchCustomersQuery>
{
    public SearchCustomersQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100.");
    }
}

internal class SearchCustomersQueryHandler : ISearchCustomersQueryHandler
{
    private readonly ICustomersContext _context;

    public SearchCustomersQueryHandler(ICustomersContext context)
    {
        _context = context;
    }

    public async Task<PaginatedList<CustomerSummaryResponse>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Customers.AsNoTracking();

        if (request.Segment.HasValue)
        {
            query = query.Where(c => c.Segment == request.Segment.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term) || c.Email.ToLower().Contains(term));
        }

        var projected = query
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CustomerSummaryResponse
            {
                Id = c.Id,
                UserId = c.UserId,
                Name = c.Name,
                Email = c.Email,
                Phone = c.Phone,
                Segment = c.Segment.ToString(),
                Status = c.Status.ToString(),
                TotalSpend = c.TotalSpend,
                OrderCount = c.OrderCount,
                CreatedAt = c.CreatedAt
            });

        return await projected.ToPaginatedListAsync(request.PageSize, request.Page, cancellationToken);
    }
}
