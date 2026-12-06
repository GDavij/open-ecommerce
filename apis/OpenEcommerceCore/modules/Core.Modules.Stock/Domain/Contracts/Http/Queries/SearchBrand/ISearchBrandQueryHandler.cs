using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.SearchBrand;

internal interface ISearchBrandQueryHandler
{
    Task<PaginatedList<SearchBrandQueryResponse>> Handle(SearchBrandQuery request, CancellationToken cancellationToken);
}
