using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Contracts;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;

public interface IAddCollaboratorSectorsCommandHandler
{
    Task Handle(AddedContractsIntegrationEvent message, CancellationToken cancellationToken = default);
}
