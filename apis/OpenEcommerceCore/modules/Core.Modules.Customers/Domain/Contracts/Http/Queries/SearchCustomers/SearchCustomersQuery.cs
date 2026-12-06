using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Contracts.Http.Models;
using Core.Modules.Customers.Domain.Enums;
using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Customers.Domain.Contracts.Http.Queries.SearchCustomers;

public record SearchCustomersQuery
{
    public CustomerSegment? Segment { get; init; }
    public string? SearchTerm { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}

public interface ISearchCustomersQueryHandler
{
    Task<PaginatedList<CustomerSummaryResponse>> Handle(SearchCustomersQuery request, CancellationToken cancellationToken);
}
