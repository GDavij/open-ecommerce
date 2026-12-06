using System.Threading;
using System.Threading.Tasks;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.GetMeasureUnit;

internal interface IGetMeasureUnitQueryHandler
{
    Task<GetMeasureUnitQueryResponse> Handle(GetMeasureUnitQuery request, CancellationToken cancellationToken);
}