using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.States.ListStates;

internal interface IListStatesQueryHandler
{
    Task<PaginatedList<ListStatesQueryResponse>> Handle(ListStatesQuery request, CancellationToken cancellationToken);
}
