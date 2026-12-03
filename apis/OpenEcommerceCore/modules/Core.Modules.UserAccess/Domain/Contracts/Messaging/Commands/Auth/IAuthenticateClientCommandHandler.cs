using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Auth;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Auth;

public interface IAuthenticateClientCommandHandler
{
    Task<AuthenticationResult> Handle(AuthenticateClientCommand message, CancellationToken cancellationToken = default);
}
