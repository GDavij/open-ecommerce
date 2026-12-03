using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProductTag;

internal interface IGetProductTagQueryHandler
{
    Task<GetProductTagQueryResponse> Handle(GetProductTagQuery request, CancellationToken cancellationToken);
}