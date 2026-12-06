using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;

public interface IDeleteCollaboratorCommandHandler
{
    Task Handle(DeletedCollaboratorIntegrationEvent message, CancellationToken cancellationToken = default);
}
