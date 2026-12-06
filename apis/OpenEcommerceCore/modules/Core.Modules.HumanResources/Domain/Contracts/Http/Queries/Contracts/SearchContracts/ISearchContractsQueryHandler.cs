using Core.Modules.Shared.Domain.DataStructures;

namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Contracts.SearchContracts;

internal interface ISearchContractsQueryHandler
{
    Task<PaginatedList<SearchContractsQueryResponse>> Handle(SearchContractsQuery request, CancellationToken cancellationToken);
}
