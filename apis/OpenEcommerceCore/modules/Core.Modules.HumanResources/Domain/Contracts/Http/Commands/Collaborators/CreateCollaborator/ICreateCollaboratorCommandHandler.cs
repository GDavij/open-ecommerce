
namespace Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.CreateCollaborator;

public interface ICreateCollaboratorCommandHandler
{
    Task<CreateCollaboratorCommandResponse> Handle(CreateCollaboratorCommand request, CancellationToken cancellationToken);
}
