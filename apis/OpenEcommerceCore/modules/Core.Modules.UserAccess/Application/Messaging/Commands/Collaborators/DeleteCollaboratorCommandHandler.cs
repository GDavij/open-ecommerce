using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;

internal class DeleteCollaboratorCommandHandler : IDeleteCollaboratorCommandHandler
{
    private readonly IUserAccessContext _dbContext;

    public DeleteCollaboratorCommandHandler(IUserAccessContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(DeletedCollaboratorIntegrationEvent message, CancellationToken cancellationToken = default)
    {
        var collaboratorId = message.Id;
        var existentCollaborator = await _dbContext.Collaborators
            .FirstOrDefaultAsync(c => c.CollaboratorModuleId == collaboratorId, cancellationToken);
        
        if (existentCollaborator is null)
        {
            return;
        }
        
        existentCollaborator.Delete();
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
