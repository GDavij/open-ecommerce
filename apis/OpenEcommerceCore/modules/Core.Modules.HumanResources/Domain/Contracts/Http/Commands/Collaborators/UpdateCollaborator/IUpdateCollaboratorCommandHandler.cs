
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.UpdateCollaborator;

internal interface IUpdateCollaboratorCommandHandler
{
    Task<UpdateCollaboratorCommandResponse> Handle(UpdateCollaboratorCommand request, CancellationToken cancellationToken);
}
