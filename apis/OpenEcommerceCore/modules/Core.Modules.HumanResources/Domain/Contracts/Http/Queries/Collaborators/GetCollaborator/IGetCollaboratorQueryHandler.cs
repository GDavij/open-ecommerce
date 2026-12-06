
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.GetCollaborator;

internal interface IGetCollaboratorQueryHandler
{
    Task<GetCollaboratorQueryResponse> Handle(GetCollaboratorQuery request, CancellationToken cancellationToken);
}
