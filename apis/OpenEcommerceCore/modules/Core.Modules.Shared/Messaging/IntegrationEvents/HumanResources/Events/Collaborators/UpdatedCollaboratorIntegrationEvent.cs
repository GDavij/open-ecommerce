using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;

public record UpdatedCollaboratorIntegrationEvent
{
    public CollaboratorUpdatedDto CollaboratorUpdated { get; init; } = default!;

    public static UpdatedCollaboratorIntegrationEvent CreateEvent(CollaboratorUpdatedDto collaboratorUpdated)
    {
        return new UpdatedCollaboratorIntegrationEvent
        {
            CollaboratorUpdated = collaboratorUpdated
        };
    }
}
