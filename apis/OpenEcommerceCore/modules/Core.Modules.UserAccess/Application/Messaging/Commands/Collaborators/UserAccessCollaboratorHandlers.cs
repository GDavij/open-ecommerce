using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;

/// <summary>Routes HR account provisioning to the existing internal UserAccess handler.</summary>
public sealed class UserAccessCollaboratorHandlers
{
    public Task Handle(
        CreatedCollaboratorIntegrationEvent message,
        ICreateCollaboratorCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.Handle(message, cancellationToken);
}
