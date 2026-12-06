using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Contracts.Http.Queries.Collaborators.GetCollaborator;
using Core.Modules.HumanResources.Domain.Contracts.Services;
using Core.Modules.HumanResources.Domain.Exceptions.Collaborators;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Application.Http.Queries.Collaborators.GetCollaborator;

internal class GetCollaboratorQueryHandler : IGetCollaboratorQueryHandler
{
    private readonly IHumanResourcesContext _dbContext;
    private readonly ICollaboratorAccessBridge _collaboratorAccessBridge;
    
    public GetCollaboratorQueryHandler(
        IHumanResourcesContext dbContext,
        ICollaboratorAccessBridge collaboratorAccessBridge)
    {
        _dbContext = dbContext;
        _collaboratorAccessBridge = collaboratorAccessBridge;
    }

    public async Task<GetCollaboratorQueryResponse> Handle(GetCollaboratorQuery request, CancellationToken cancellationToken)
    {
        var administratorsIds = await _collaboratorAccessBridge.GetAdministratorIdsAsync(cancellationToken); 
        var existentCollaborator = await _dbContext.Collaborators
            .Include(c => c.Contracts)
                .ThenInclude(c => c.ContributionYears)
                    .ThenInclude(c => c.WorkHours)
            .Include(c => c.Addresses)
                .ThenInclude(c => c.State)
            .Include(c => c.SocialLinks)
            .FirstOrDefaultAsync(c => c.Id == request.Id && !administratorsIds.Contains(c.Id), cancellationToken);

        if (existentCollaborator is null)
        {
            throw new InvalidCollaboratorException(request.Id);
        }
        
        var response = new GetCollaboratorQueryResponse
        {
            Id = existentCollaborator.Id,
            FirstName = existentCollaborator.FirstName,
            LastName = existentCollaborator.LastName,
            Description = existentCollaborator.Description,
            Age = existentCollaborator.Age,
            Email = existentCollaborator.Email,
            Phone = existentCollaborator.Phone,
            TotalContributionYears = existentCollaborator.TotalContributionYears,
            TotalHoursWorked = existentCollaborator.TotalHoursWorked,
            IsAdmin = await _collaboratorAccessBridge.IsAdminAsync(existentCollaborator.Id, cancellationToken),
            IsDeleted = await _collaboratorAccessBridge.IsDeletedAsync(existentCollaborator.Id, cancellationToken),
            Contracts = existentCollaborator.Contracts.Select(c => new GetCollaboratorQueryResponse.ContractResponse
            {
                Id = c.Id,
                CollaboratorId = c.CollaboratorId,
                Name = c.Name,
                CollaboratorSector = c.Sector,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                IsInForce = !c.Broken && DateTime.UtcNow <= c.EndDate,
                MonthlySalary = c.MonthlySalary,
                Expired = c.Expired,
                Broken = c.Broken,
                Deleted = c.Deleted
            }).ToList(),
            Addresses = existentCollaborator.Addresses.Select(a => new GetCollaboratorQueryResponse.AddressResponse
            {
                Id = a.Id,
                CollaboratorId = a.CollaboratorId,
                State = new GetCollaboratorQueryResponse.AddressResponse.StateResponse
                {
                    Id = a.State.Id,
                    Name = a.State.Name,
                    ShortName = a.State.ShortName
                },
                ZipCode = a.ZipCode,
                Neighbourhood = a.Neighbourhood,
                Street = a.Street
            }).ToList(),
            SocialLinks = existentCollaborator.SocialLinks.Select(s => new GetCollaboratorQueryResponse.SocialLinkResponse
            {
                Id = s.Id,
                CollaboratorId = (Guid)s.CollaboratorId!,
                SocialMedia = s.SocialMedia,
                URL = s.URL
            }).ToList()
        };

        return response; 
    }
}