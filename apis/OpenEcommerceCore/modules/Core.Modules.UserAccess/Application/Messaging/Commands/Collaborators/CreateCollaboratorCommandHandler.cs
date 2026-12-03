using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.Constants;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Collaborators;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Collaborators;

internal class CreateCollaboratorCommandHandler : ICreateCollaboratorCommandHandler
{
    private readonly IUserAccessContext _dbContext;
    private readonly ISecurityService _securityService;

    public CreateCollaboratorCommandHandler(IUserAccessContext dbContext, ISecurityService securityService)
    {
        _dbContext = dbContext;
        _securityService = securityService;
    }

    public async Task Handle(CreatedCollaboratorIntegrationEvent message, CancellationToken cancellationToken = default)
    {
        var createdCollaborator = message.CollaboratorCreated;
        var existentCollaborator = await _dbContext.Collaborators
            .FirstOrDefaultAsync(c =>
                c.Email == createdCollaborator.Email &&
                c.Deleted == false, cancellationToken);

        if (existentCollaborator != null)
        {
            return;
        }

        byte[] securityKey = _securityService.GenerateSecurityKey();
        byte[] derivedPassword = await _securityService.DerivePassword(
            createdCollaborator.Password,
            securityKey,
            cancellationToken);

        var role = BuiltInRoles.IsKnown(createdCollaborator.Role) ? createdCollaborator.Role : null;
        var isAdmin = createdCollaborator.IsAdmin || string.Equals(role, BuiltInRoles.Administrator, StringComparison.Ordinal);

        var collaborator = Collaborator.Create(
            Guid.NewGuid(), 
            createdCollaborator.Id,
            createdCollaborator.Email,
            derivedPassword,
            securityKey,
            isAdmin,
            createdCollaborator.Sectors,
            role);

        _dbContext.Collaborators.Add(collaborator);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
