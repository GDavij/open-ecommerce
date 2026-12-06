using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.DeleteAdministrator;

internal interface IDeleteAdministratorCommandHandler
{
    Task<DeleteResult> Handle(DeleteAdministratorCommand request, CancellationToken cancellationToken);
}
