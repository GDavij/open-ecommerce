using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchSuppliers;

public interface ISearchSuppliersQueryHandler
{
    Task<PaginatedList<SearchSuppliersQueryResponse>> Handle(SearchSuppliersQuery request, CancellationToken cancellationToken);
}
