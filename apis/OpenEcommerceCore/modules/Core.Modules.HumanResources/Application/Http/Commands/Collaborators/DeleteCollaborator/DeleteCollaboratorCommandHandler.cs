using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.DynamicData.Resolvers;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.DeleteCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.HumanResources.Domain.Extensions;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Application.Http.Commands.Collaborators.DeleteCollaborator;

internal class DeleteCollaboratorCommandHandler : IDeleteCollaboratorCommandHandler
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly ICurrentCollaboratorAsyncResolver _currentCollaborator;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;
    
    public DeleteCollaboratorCommandHandler(
        IHumanResourcesContext dbContext,
        IMessageBus bus,
        ICurrentCollaboratorAsyncResolver currentCollaborator,
        ICollaboratorAccessBridge collaboratorAccessBridge)
    {
        _dbContext = dbContext;
        _bus = bus;
        _currentCollaborator = currentCollaborator;
        _collaboratorAccessBridge = collaboratorAccessBridge;
    }

    public async Task Handle(DeleteCollaboratorCommand request, CancellationToken cancellationToken)
    {
        var currentCollaborator = await _currentCollaborator.ResolveAsync();

        var existentCollaborator = await _dbContext.Collaborators
            .Include(c => c.Contracts)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (existentCollaborator is null)
        {
            throw new InvalidCollaboratorException(request.Id);
        }

        if (await _collaboratorAccessBridge.IsDeletedAsync(existentCollaborator.Id, cancellationToken))
        {
            throw new AlreadyDeletedCollaboratorException(existentCollaborator.Id);
        }

        var currentCollaboratorIsAdmin = await _collaboratorAccessBridge.IsAdminAsync(currentCollaborator.Id, cancellationToken);
        var existentCollaboratorIsAdmin = await _collaboratorAccessBridge.IsAdminAsync(existentCollaborator.Id, cancellationToken);

        if (!currentCollaboratorIsAdmin && existentCollaboratorIsAdmin)
        {
            throw new MissingAdministrativePrivilegesException("Delete a Administrator");
        }

        var existentCollaboratorSectors = existentCollaborator.Contracts
            .WhereValidContracts()
            .Select(c => c.Sector)
            .Distinct();
        
        if (!currentCollaboratorIsAdmin && existentCollaboratorSectors.Contains(ECollaboratorSector.HumanResources))
        {
            throw new MissingAdministrativePrivilegesException("Delete a Human Resources Collaborator");
        }

        foreach (var contract in existentCollaborator.Contracts)
        {
            contract.MarkDeleted();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        //TODO: Add Retry with Polly
        await _bus.PublishAsync(DeletedCollaboratorIntegrationEvent.CreateEvent(existentCollaborator.Id));
    }
}