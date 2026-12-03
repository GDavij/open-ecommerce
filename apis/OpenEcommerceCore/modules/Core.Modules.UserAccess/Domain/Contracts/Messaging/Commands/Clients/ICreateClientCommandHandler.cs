using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Clients;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Clients;

public interface ICreateClientCommandHandler
{
    Task Handle(CreateClientCommand message, CancellationToken cancellationToken = default);
}
