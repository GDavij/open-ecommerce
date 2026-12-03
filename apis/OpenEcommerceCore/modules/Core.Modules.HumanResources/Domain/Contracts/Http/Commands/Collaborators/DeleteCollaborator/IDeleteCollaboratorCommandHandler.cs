
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.DeleteCollaborator;

internal interface IDeleteCollaboratorCommandHandler
{
    Task Handle(DeleteCollaboratorCommand request, CancellationToken cancellationToken);
}
