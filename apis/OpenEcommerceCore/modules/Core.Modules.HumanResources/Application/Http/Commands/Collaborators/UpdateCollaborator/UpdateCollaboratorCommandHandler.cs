using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.DynamicData.Resolvers;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.UpdateCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.HumanResources.Domain.Exceptions.State;
using Core.Modules.HumanResources.Domain.Extensions;
using Core.Modules.HumanResources.Domain.Mappings;
using Core.Modules.Shared.Domain.BusinessHierarchy;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Wolverine;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Application.Http.Commands.Collaborators.UpdateCollaborator;

internal class UpdateCollaboratorCommandHandler : IUpdateCollaboratorCommandHandler
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly IMessageBus _bus;
    private readonly IAppConfigService _configService;
    private readonly ICurrentCollaboratorAsyncResolver _currentCollaborator;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;

    public UpdateCollaboratorCommandHandler(
        IHumanResourcesContext dbContext,
        IMessageBus bus,
        IAppConfigService configService,
        ICurrentCollaboratorAsyncResolver currentCollaborator,
        ICollaboratorAccessBridge collaboratorAccessBridge)
    {
        _dbContext = dbContext;
        _bus = bus;
        _configService = configService;
        _currentCollaborator = currentCollaborator;
        _collaboratorAccessBridge = collaboratorAccessBridge;
    }

    public async Task<UpdateCollaboratorCommandResponse> Handle(UpdateCollaboratorCommand request, CancellationToken cancellationToken)
    {
        Collaborator currentCollaborator = await _currentCollaborator.ResolveAsync();
        
        var deletedCollaborators = await _collaboratorAccessBridge.GetDeletedCollaboratorIdsAsync(cancellationToken);
        var conflictCollaborator = await _dbContext.Collaborators.FirstOrDefaultAsync(c => 
                    c.Id != request.Id &&
                    !deletedCollaborators.Contains(c.Id) &&
                    (c.Email == request.Email || c.Phone == request.Phone), cancellationToken);
        
        if (conflictCollaborator is not null)
        {
            throw new AlreadyExistentCollaboratorException(request.Email, request.Phone);
        }
        
        var existentCollaborator = await _dbContext.Collaborators
            .Include(c => c.Addresses)
            .Include(c => c.SocialLinks)
            .Include(c => c.Contracts)
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        
        if (existentCollaborator is null)
        {
            throw new InvalidCollaboratorException(request.Id);
        }
        
        bool currentCollaboratorIsAdmin = await _collaboratorAccessBridge.IsAdminAsync(currentCollaborator.Id, cancellationToken);
        bool existentCollaboratorIsAdmin = await _collaboratorAccessBridge.IsAdminAsync(existentCollaborator.Id, cancellationToken);
        
        if (!currentCollaboratorIsAdmin && existentCollaboratorIsAdmin)
        {
            throw new MissingAdministrativePrivilegesException("Update Administrator");
        }
        
        var existentCollaboratorSectors = existentCollaborator.Contracts
            .WhereValidContracts()
            .Select(c => c.Sector)
            .Distinct();
        
        if (!currentCollaboratorIsAdmin && existentCollaboratorSectors.Contains(ECollaboratorSector.HumanResources) && currentCollaborator.Id != existentCollaborator.Id)
        {
            throw new MissingAdministrativePrivilegesException("Update other Human Resources Collaborator");
        }

        var sentAddressesStates = request.Addresses
            .Select(a => a.StateId)
            .Distinct()
            .ToList();
        
        var validAddressesStates = await _dbContext.States
            .Where(s => sentAddressesStates.Contains(s.Id))
            .ToListAsync(cancellationToken);

        if (validAddressesStates.Count < sentAddressesStates.Count)
        {
            var validAddressesStatesIds = validAddressesStates.Select(v => v.Id);
            var firstInvalidState = sentAddressesStates.First(s => !validAddressesStatesIds.Contains(s));
            
            throw new InvalidStateException(firstInvalidState);
        }
        
        bool shouldPublishUpdatedCollaboratorEvent = request.Password is not null || existentCollaborator.Email != request.Email;

        using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        
        existentCollaborator.CorrectProfile(
            request.FirstName,
            request.LastName,
            request.Description,
            request.Age,
            request.Email,
            request.Phone);

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        _dbContext.SocialLinks.RemoveRange(existentCollaborator.SocialLinks);

         var updatedSocialLinks = request.SocialLinks.Select(s => new SocialLink
         {
             Id = Guid.NewGuid(),
             Collaborator = existentCollaborator,
             SocialMedia = s.SocialMedia,
             URL = s.Url
         }).ToList();
       
        _dbContext.SocialLinks.AddRange(updatedSocialLinks);

        _dbContext.Addresses.RemoveRange(existentCollaborator.Addresses);
        
        var updatedAddresses = request.Addresses.Select(a => Address.Create(
            validAddressesStates.First(va => va.Id == a.StateId),
            a.Neighbourhood,
            a.Street,
            a.ZipCode,
            existentCollaborator)).ToList();
        
        _dbContext.Addresses.AddRange(updatedAddresses);
        
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        
        if (shouldPublishUpdatedCollaboratorEvent)
        {
            //TODO: Add Retry with Polly
            await _bus.PublishAsync(UpdatedCollaboratorIntegrationEvent.CreateEvent(existentCollaborator.MapToUpdatedDto(request.Password)));
        }
        
        return UpdateCollaboratorCommandResponse.Respond(existentCollaborator.Id, _configService);
    }
}