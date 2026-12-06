using Core.Modules.Shared.Domain.Constants;
using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.Collaborators.CreateCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Http.Commands.SharedSchemas;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Core.Modules.HumanResources.Domain.Exceptions.State;
using Core.Modules.HumanResources.Domain.Mappings;
using Core.Modules.Shared.Domain.Contracts.Services;
using Core.Modules.Shared.Messaging.IntegrationEvents.HumanResources.Events.Collaborators;
using Wolverine.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Application.Http.Commands.Collaborators.CreateCollaborator;

internal class CreateCollaboratorCommandHandler : ICreateCollaboratorCommandHandler
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly IDbContextOutbox _outbox;
    private readonly IAppConfigService _configService;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;
    
    public CreateCollaboratorCommandHandler(
        IHumanResourcesContext dbContext,
        IDbContextOutbox outbox,
        IAppConfigService configService,
        ICollaboratorAccessBridge collaboratorAccessBridge)
    {
        _dbContext = dbContext;
        _outbox = outbox;
        _configService = configService;
        _collaboratorAccessBridge = collaboratorAccessBridge;
    }

    public async Task<CreateCollaboratorCommandResponse> Handle(CreateCollaboratorCommand request, CancellationToken cancellationToken)
    {
        var deletedCollaborators = await _collaboratorAccessBridge.GetDeletedCollaboratorIdsAsync(cancellationToken);       
        
        var existentCollaborator = await _dbContext.Collaborators.FirstOrDefaultAsync(c => !deletedCollaborators.Contains(c.Id) && (c.Email == request.Email || c.Phone == request.Phone), cancellationToken);
        if (existentCollaborator is not null)
        {
            throw new AlreadyExistentCollaboratorException(request.Email, request.Phone);
        }

        var addressesSent = request.Addresses.Select(a => a.StateId).Distinct().ToList();
        var validAddressesStates = await _dbContext.States.Where(s => addressesSent.Contains(s.Id)).ToListAsync(cancellationToken);

        if (validAddressesStates.Count < addressesSent.Count)
        {
            var validGuids = validAddressesStates.Select(va => va.Id);
            var firstInvalidId = addressesSent.First(a => !validGuids.Contains(a));
            
            throw new InvalidStateException(firstInvalidId);
        }
        
        foreach(var contract in request.Contracts)
        {
            for (var year = contract.StartDate.Year; year <= contract.EndDate.Year; year++)
            {
                if (contract.ContributionsYears.Exists(c => c.Year == year)) continue;
                
                var contributionYear = new ContractRequestSchema.ContributionYears
                {
                    Year = year,
                    WorkHours = new List<ContractRequestSchema.ContributionYears.WorkHour>()
                };
                contract.ContributionsYears.Add(contributionYear);
            }
        }
        
        var collaborator = Collaborator.Register(
            request.FirstName,
            request.LastName,
            request.Description,
            request.Age,
            request.Email,
            request.Phone,
            request.Addresses.Select(a => Address.Create(
                validAddressesStates.First(va => va.Id == a.StateId),
                a.Neighbourhood,
                a.Street,
                a.ZipCode)).ToList(),
            request.Contracts.Select(c => Contract.Open(
                c.Name,
                c.Sector,
                c.StartDate,
                c.EndDate,
                c.MonthlySalary,
                c.Broken,
                c.ContributionsYears.Select(cy => new ContributionYear
                {
                    Id = Guid.NewGuid(),
                    Year = cy.Year,
                    WorkHours = cy.WorkHours.Select(w => new WorkHour
                    {
                        Id = Guid.NewGuid(),
                        Date = w.Date,
                        Start = w.Start,
                        End = w.End,
                    }).ToList()
                }).ToList())).ToList(),
            allowEmptyAddress: string.Equals(request.Role, BuiltInRoles.Driver, StringComparison.OrdinalIgnoreCase));

        _dbContext.Collaborators.Add(collaborator);

        var role = string.IsNullOrWhiteSpace(request.Role) ? null : request.Role.Trim();
        await PublishAndSaveAsync((DbContext)_dbContext, _outbox, collaborator, request.Password, role, cancellationToken);

        return CreateCollaboratorCommandResponse.Respond(_configService);
    }

    internal static async Task PublishAndSaveAsync(
        DbContext context,
        IDbContextOutbox outbox,
        Collaborator collaborator,
        string password,
        string? role,
        CancellationToken cancellationToken)
    {
        outbox.Enroll(context);
        var isAdmin = string.Equals(role, BuiltInRoles.Administrator, StringComparison.Ordinal);
        await outbox.PublishAsync(CreatedCollaboratorIntegrationEvent.CreateEvent(
            collaborator.MapToCreatedDto(password, isAdmin, role)));
        if (string.Equals(role, BuiltInRoles.Driver, StringComparison.Ordinal))
        {
            await outbox.PublishAsync(new DriverRegisteredIntegrationEvent(
                collaborator.Id,
                $"{collaborator.FirstName} {collaborator.LastName}".Trim(),
                collaborator.Phone));
        }
        await outbox.SaveChangesAndFlushMessagesAsync(cancellationToken);
    }
}