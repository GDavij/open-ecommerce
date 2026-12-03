using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.Stock.Domain.Contracts.Http.Queries.ListMeasureUnits;

internal interface IListMeasureUnitsQueryHandler
{
    Task<PaginatedList<ListMeasureUnitsQueryResponse>> Handle(ListMeasureUnitsQuery request, CancellationToken cancellationToken);
}
