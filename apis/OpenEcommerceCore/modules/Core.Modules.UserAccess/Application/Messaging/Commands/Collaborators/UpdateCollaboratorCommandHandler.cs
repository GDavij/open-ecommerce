using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;

internal class UpdateCollaboratorCommandHandler : IUpdateCollaboratorCommandHandler
{
    private readonly IUserAccessContext _dbContext;
    private readonly ISecurityService _securityService;

    public UpdateCollaboratorCommandHandler(IUserAccessContext dbContext, ISecurityService securityService)
    {
        _dbContext = dbContext;
        _securityService = securityService;
    }

    public async Task Handle(UpdatedCollaboratorIntegrationEvent message, CancellationToken cancellationToken = default)
    {
        var updatedCollaboratorInfo = message.CollaboratorUpdated;
        
        var updatedCollaborator = await _dbContext.Collaborators
            .FirstOrDefaultAsync(c => c.CollaboratorModuleId == updatedCollaboratorInfo.Id, cancellationToken);
        
        if (updatedCollaborator is null)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(updatedCollaboratorInfo.Email))
        {
            updatedCollaborator.ChangeEmail(updatedCollaboratorInfo.Email);
        }

        if (updatedCollaboratorInfo.Password is not null)
        {
            var newDerivedPassword = await _securityService.DerivePassword(
                updatedCollaboratorInfo.Password,
                updatedCollaborator.SecurityKey,
                cancellationToken);

            updatedCollaborator.ChangePassword(newDerivedPassword);
        }
        
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
