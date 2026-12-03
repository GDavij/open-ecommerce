using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;

public interface ISignUpClientCommandHandler
{
    Task<ValidationResult<SignUpClientResponse>> Handle(SignUpClientCommand request, CancellationToken cancellationToken);
}
