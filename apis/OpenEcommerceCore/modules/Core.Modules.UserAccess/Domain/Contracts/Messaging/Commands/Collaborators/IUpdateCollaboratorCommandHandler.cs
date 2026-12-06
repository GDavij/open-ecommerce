using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;

public interface IUpdateCollaboratorCommandHandler
{
    Task Handle(UpdatedCollaboratorIntegrationEvent message, CancellationToken cancellationToken = default);
}
