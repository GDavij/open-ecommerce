using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Collaborators;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators;

namespace Core.Modules.UserAccess.Application.Messaging.Queries.Collaborators;

internal class GetDeletedCollaboratorsIdsQueryHandler : IGetDeletedCollaboratorsIdsQueryHandler
{
    private readonly IUserAccessContext _dbContext;

    public GetDeletedCollaboratorsIdsQueryHandler(IUserAccessContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<EvaluationResult<HashSet<Guid>>> Handle(GetDeletedCollaboratorsIdsCommandQuery message, CancellationToken cancellationToken = default)
    {
        var deletedCollaborators = _dbContext.Collaborators
            .Where(c => c.Deleted && c.CollaboratorModuleId != null)
            .Select(c => c.CollaboratorModuleId!.Value)
            .ToHashSet();

        return Task.FromResult(new EvaluationResult<HashSet<Guid>>(deletedCollaborators));
    }
}
