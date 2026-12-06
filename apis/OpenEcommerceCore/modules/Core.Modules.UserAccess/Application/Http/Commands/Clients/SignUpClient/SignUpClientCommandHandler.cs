using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Shared.Domain.ResultObjects;
using Core.Modules.Shared.Messaging.IntegrationEvents.UserAccess.Events.Clients;
using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Contracts.Http.Commands.Clients.SignUpClient;
using Core.Modules.UserAccess.Domain.Contracts.Services;
using Core.Modules.UserAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Wolverine;

namespace Core.Modules.UserAccess.Application.Http.Commands.Clients.SignUpClient;

internal class SignUpClientCommandHandler : ISignUpClientCommandHandler
{
    private readonly IUserAccessContext _dbContext;
    private readonly ISecurityService _securityService;
    private readonly IMessageBus _bus;

    public SignUpClientCommandHandler(
        IUserAccessContext dbContext,
        ISecurityService securityService,
        IMessageBus bus)
    {
        _dbContext = dbContext;
        _securityService = securityService;
        _bus = bus;
    }

    public async Task<ValidationResult<SignUpClientResponse>> Handle(SignUpClientCommand request, CancellationToken cancellationToken)
    {
        var existentClient = await _dbContext.Clients
            .FirstOrDefaultAsync(c => c.Email == request.Email && !c.Deleted, cancellationToken);

        if (existentClient is not null)
        {
            return ValidationResult<SignUpClientResponse>.Error(HttpStatusCode.Conflict);
        }

        var securityKey = _securityService.GenerateSecurityKey();
        var hashedPassword = await _securityService.DerivePassword(request.Password, securityKey, cancellationToken);

        var clientId = Guid.NewGuid();
        var clientModuleId = Guid.NewGuid();

        var client = Client.Create(
            clientId,
            clientModuleId,
            request.Email,
            hashedPassword,
            securityKey);

        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _bus.PublishAsync(ClientCreatedIntegrationEvent.CreateEvent(
            client.Id,
            client.ClientModuleId,
            client.Email,
            request.FirstName,
            request.LastName,
            client.CreatedAt));

        var response = new SignUpClientResponse(
            client.Id,
            client.ClientModuleId,
            client.Email,
            client.CreatedAt);

        return ValidationResult<SignUpClientResponse>.Success(response, HttpStatusCode.Created);
    }
}
