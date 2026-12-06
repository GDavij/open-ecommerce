using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetBrand;

public interface IGetBrandQueryHandler
{
    Task<GetBrandQueryResponse> Handle(GetBrandQuery request, CancellationToken cancellationToken);
}