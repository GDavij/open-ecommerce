using System;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Messaging.Commands.UserAccess.Clients;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Messaging.Commands.Clients;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Application.Messaging.Commands.Clients;

internal class CreateClientCommandHandler : ICreateClientCommandHandler
{
    private readonly IUserAccessContext _dbContext;
    private readonly ISecurityService _securityService;

    public CreateClientCommandHandler(IUserAccessContext dbContext, ISecurityService securityService)
    {
        _dbContext = dbContext;
        _securityService = securityService;
    }
    
    public async Task Handle(CreateClientCommand message, CancellationToken cancellationToken = default)
    {
        var existingClient = await _dbContext.Clients
            .FirstOrDefaultAsync(c => 
                c.Email == message.Email &&
                c.Deleted == false, cancellationToken);

        if (existingClient != null)
        {
            return;
        }

        byte[] securityKey = _securityService.GenerateSecurityKey();
        byte[] derivedPassword = await _securityService.DerivePassword(
            message.Password,
            securityKey,
            cancellationToken);

        var client = Client.Create(
            Guid.NewGuid(),
            message.ClientModuleId,
            message.Email,
            derivedPassword,
            securityKey);

        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
