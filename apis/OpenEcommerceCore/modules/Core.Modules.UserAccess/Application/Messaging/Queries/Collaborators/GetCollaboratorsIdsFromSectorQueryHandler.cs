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

internal class GetCollaboratorsIdsFromSectorQueryHandler : IGetCollaboratorsIdsFromSectorQueryHandler
{
    private readonly IUserAccessContext _dbContext;

    public GetCollaboratorsIdsFromSectorQueryHandler(IUserAccessContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<EvaluationResult<HashSet<Guid>>> Handle(GetCollaboratorsIdsFromSectorQuery message, CancellationToken cancellationToken = default)
    {
        var collaborators = _dbContext.Collaborators
            .Where(c => c.Sectors.Contains(message.Sector))
            .Select(c => c.CollaboratorModuleId!.Value)
            .ToHashSet();

        return Task.FromResult(new EvaluationResult<HashSet<Guid>>(collaborators));
    }
}
