using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchProduct;

internal interface ISearchProductQueryHandler
{
    Task<PaginatedList<SearchProductQueryResponse>> Handle(SearchProductQuery request, CancellationToken cancellationToken);
}
