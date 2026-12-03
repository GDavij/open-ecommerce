using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Collaborators;

namespace Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators;

public interface IGetCollaboratorsIdsFromSectorQueryHandler
{
    Task<EvaluationResult<HashSet<Guid>>> Handle(GetCollaboratorsIdsFromSectorQuery message, CancellationToken cancellationToken = default);
}
