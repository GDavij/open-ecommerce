using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;

namespace Core.Modules.UserAccess.Domain.Contracts.Http.Queries.Auth.GetPermissions;

public interface IGetPermissionsQueryHandler
{
    Task<EvaluationResult<IEnumerable<string>>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken);
}
