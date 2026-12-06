using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetSupplier;

public interface IGetSupplierQueryHandler
{
    Task<GetSupplierQueryResponse> Handle(GetSupplierQuery request, CancellationToken cancellationToken);
}
