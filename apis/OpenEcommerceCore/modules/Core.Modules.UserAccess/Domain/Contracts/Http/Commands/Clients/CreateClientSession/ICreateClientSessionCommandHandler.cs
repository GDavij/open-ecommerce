using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.CreateClientSession;

public interface ICreateClientSessionCommandHandler 
{
    Task<ValidationResult<CreateClientSessionResponse>> Handle(CreateClientSessionCommand request, CancellationToken cancellationToken);
}
