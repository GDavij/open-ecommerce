using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.DynamicData.Resolvers;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Contracts.DeleteContract;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.HumanResources.Domain.Exceptions.Contracts;
using Core.Modules.HumanResources.Domain.Extensions;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Contracts;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Application.Http.Commands.Contracts.DeleteContract;

internal class DeleteContractCommandHandler : IDeleteContractCommandHandler
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly ICurrentCollaboratorAsyncResolver _currentCollaborator;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;
    private readonly IMessageBus _bus;
    
    public DeleteContractCommandHandler(
        IHumanResourcesContext dbContext,
        ICurrentCollaboratorAsyncResolver currentCollaborator,
        ICollaboratorAccessBridge collaboratorAccessBridge,
        IMessageBus bus)
    {
        _dbContext = dbContext;
        _currentCollaborator = currentCollaborator;
        _collaboratorAccessBridge = collaboratorAccessBridge;
        _bus = bus;
    }

    public async Task Handle(DeleteContractCommand request, CancellationToken cancellationToken)
    {
        var existentContract = await _dbContext.Contracts
            .Include(c => c.Collaborator)
                .ThenInclude(c => c.Contracts)
            .WhereValidContracts()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (existentContract is null)
        {
            throw new InvalidContractException(request.Id);
        }
        
        var existentCollaborator = existentContract.Collaborator;
        var existentCollaboratorIsAdmin = await _collaboratorAccessBridge.IsAdminAsync(existentCollaborator.Id, cancellationToken);
        if (existentCollaboratorIsAdmin)
        {
            throw new AdminCannotHaveContractsException();
        }
        
        var currentCollaborator = await _currentCollaborator.ResolveAsync(); 
        var currentCollaboratorIsAdmin = await _collaboratorAccessBridge.IsAdminAsync(currentCollaborator.Id, cancellationToken);

        var existentCollaboratorSectors = existentCollaborator.Contracts
            .WhereValidContracts()
            .Select(c => c.Sector)
            .ToHashSet();

        if (!currentCollaboratorIsAdmin && existentCollaboratorSectors.Contains(ECollaboratorSector.HumanResources))
        {
            throw new MissingAdministrativePrivilegesException("Delete human resources collaborator contract");
        }

        bool shouldDeleteCollaborator = existentCollaboratorSectors.Count == 1; 

        existentContract.MarkDeleted();
        
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        await _bus.PublishAsync(BrokeContractIntegrationEvent.CreateEvent(existentCollaborator.Id, existentContract.Sector));

        if (shouldDeleteCollaborator)
        {
            await _bus.PublishAsync(DeletedCollaboratorIntegrationEvent.CreateEvent(existentCollaborator.Id));
        }
    }
}