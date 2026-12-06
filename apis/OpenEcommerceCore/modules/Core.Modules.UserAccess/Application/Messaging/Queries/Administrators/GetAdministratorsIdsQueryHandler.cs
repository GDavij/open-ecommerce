using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Administrators;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Administrators;

namespace Core.Modules.UserAccess.Application.Messaging.Queries.Administrators;

internal class GetAdministratorsIdsQueryHandler : IGetAdministratorsIdsQueryHandler
{
    private readonly IUserAccessContext _dbContext;

    public GetAdministratorsIdsQueryHandler(IUserAccessContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<EvaluationResult<HashSet<Guid>>> Handle(GetAdministratorsIdsQuery message, CancellationToken cancellationToken = default)
    {
        var administrators = _dbContext.Collaborators
            .Where(c => !c.Deleted && c.IsAdmin)
            .Select(c => c.Id)
            .ToHashSet();

        return Task.FromResult(new EvaluationResult<HashSet<Guid>>(administrators));
    }
}
