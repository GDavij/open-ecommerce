using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetProduct;

public interface IGetProductQueryHandler
{
    Task<GetProductQueryResponse> Handle(GetProductQuery request, CancellationToken cancellationToken);
}