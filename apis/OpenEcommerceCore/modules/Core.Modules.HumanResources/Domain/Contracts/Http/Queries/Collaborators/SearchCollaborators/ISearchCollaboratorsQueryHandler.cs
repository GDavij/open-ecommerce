
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;

public interface ISearchCollaboratorsQueryHandler
{
    Task<List<SearchCollaboratorsQueryResponse>> Handle(SearchCollaboratorsQuery request, CancellationToken cancellationToken);
}
