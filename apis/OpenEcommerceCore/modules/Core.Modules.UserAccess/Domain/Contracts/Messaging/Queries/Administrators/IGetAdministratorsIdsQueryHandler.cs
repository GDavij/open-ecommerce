using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Administrators;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Administrators;

public interface IGetAdministratorsIdsQueryHandler
{
    Task<EvaluationResult<HashSet<Guid>>> Handle(GetAdministratorsIdsQuery message, CancellationToken cancellationToken = default);
}
