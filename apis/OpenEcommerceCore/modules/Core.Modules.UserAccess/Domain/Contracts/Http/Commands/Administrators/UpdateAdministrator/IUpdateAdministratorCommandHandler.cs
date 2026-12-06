using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Administrators.UpdateAdministrator;

internal interface IUpdateAdministratorCommandHandler
{
    Task<UpdateResult> Handle(UpdateAdministratorCommand request, CancellationToken cancellationToken);
}
