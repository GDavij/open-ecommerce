using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Helpers;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.Queries.UserAccess.Collaborators;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Queries.Collaborators;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Queries.Collaborators;

internal class GetCollaboratorIsDeletedQueryHandler : IGetCollaboratorIsDeletedQueryHandler
{
    private readonly IUserAccessContext _dbContext;

    public GetCollaboratorIsDeletedQueryHandler(IUserAccessContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EvaluationResult<ValueTypeWrapper<bool>>> Handle(GetCollaboratorIsDeletedQuery message, CancellationToken cancellationToken = default)
    {
        var collaboratorId = message.Id;
        
        var existentCollaborator = await _dbContext.Collaborators
            .FirstAsync(c => c.CollaboratorModuleId == collaboratorId, cancellationToken);
        
        var valueResult = new ValueTypeWrapper<bool>(existentCollaborator.Deleted);
        return new EvaluationResult<ValueTypeWrapper<bool>>(valueResult);
    }
}
