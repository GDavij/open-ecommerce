using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Dtos;

namespace Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;

public record CreatedCollaboratorIntegrationEvent
{
    public CollaboratorCreatedDto CollaboratorCreated { get; init; } = default!;

    public static CreatedCollaboratorIntegrationEvent CreateEvent(CollaboratorCreatedDto collaboratorCreated)
    {
        return new CreatedCollaboratorIntegrationEvent
        {
            CollaboratorCreated = collaboratorCreated
        };
    }
}
