using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Contracts;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;

internal class AddCollaboratorSectorsCommandHandler : IAddCollaboratorSectorsCommandHandler
{
    private readonly IUserAccessContext _dbContext;

    public AddCollaboratorSectorsCommandHandler(IUserAccessContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(AddedContractsIntegrationEvent message, CancellationToken cancellationToken = default)
    {
        var collaborator = await _dbContext.Collaborators
            .FirstOrDefaultAsync(c => c.CollaboratorModuleId == message.CollaboratorId, cancellationToken);

        if (collaborator is null)
        {
            return;
        }
        
        collaborator.Sectors.AddRange(message.Sectors);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
