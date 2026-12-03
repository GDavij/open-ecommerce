using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.SearchCollaborators;

namespace Core.Modules.HumanResources.Application.Messaging;

/// <summary>Public Wolverine entrypoints for internal HR query implementations.</summary>
public sealed class HumanResourcesQueryHandlers
{
    public Task<List<SearchCollaboratorsQueryResponse>> Handle(
        SearchCollaboratorsQuery message,
        ISearchCollaboratorsQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);
}
