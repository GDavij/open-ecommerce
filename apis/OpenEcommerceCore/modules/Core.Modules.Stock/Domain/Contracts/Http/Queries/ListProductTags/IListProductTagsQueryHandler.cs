using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.ListProductTags;

internal interface IListProductTagsQueryHandler
{
    Task<PaginatedList<ListProductTagsQueryResponse>> Handle(ListProductTagsQuery request, CancellationToken cancellationToken);
}
