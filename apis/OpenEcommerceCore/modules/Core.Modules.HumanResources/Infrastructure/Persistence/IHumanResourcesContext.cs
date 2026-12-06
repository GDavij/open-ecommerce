using Core.Modules.HumanResources.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Core.Modules.HumanResources.Infrastructure.Persistence;

internal interface IHumanResourcesContext
{
    DbSet<Address> Addresses { get; set; }
    DbSet<Collaborator> Collaborators { get; set; }
    DbSet<Contract> Contracts { get; set; }
    DbSet<ContributionYear> ContributionYears { get; set; }
    DbSet<JobApplication> JobApplications { get; set; }
    DbSet<SocialLink> SocialLinks { get; set; }
    DbSet<WorkHour> WorkHours { get; set; }
    DbSet<State> States { get; init; }
    DatabaseFacade Database { get; }
    
    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}