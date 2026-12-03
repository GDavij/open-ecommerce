using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Auth;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Auth;

public interface IAuthenticateCollaboratorForSectorCommandHandler
{
    Task<AuthenticationResult> Handle(AuthenticateCollaboratorForSectorCommand message, CancellationToken cancellationToken = default);
}
