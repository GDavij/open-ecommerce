using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;
using Core.Modules.Shared.Domain.Extensions;
using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;
using Microsoft.EntityFrameworkCore;
using Core.Modules.Shared.Infrastructure.Extensions;

namespace Core.Modules.Stock.Application.Http.Queries.SearchSuppliers;

internal class SearchSuppliersQueryHandler : ISearchSuppliersQueryHandler
{
    private const int PageSize = 10;
    private readonly IStockContext _dbContext;

    public SearchSuppliersQueryHandler(IStockContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PaginatedList<SearchSuppliersQueryResponse>> Handle(SearchSuppliersQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.Suppliers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();
            query = query.Where(s => s.Name.ToLower().Contains(term) || s.Email.ToLower().Contains(term));
        }

        return await query
            .OrderBy(s => s.Name)
            .Select(s => new SearchSuppliersQueryResponse(
                s.Id,
                s.Name,
                s.Email,
                s.Phone,
                s.SalesNumber,
                s.Products.Count))
            .ToPaginatedListAsync(PageSize, request.Page, cancellationToken);
    }
}
