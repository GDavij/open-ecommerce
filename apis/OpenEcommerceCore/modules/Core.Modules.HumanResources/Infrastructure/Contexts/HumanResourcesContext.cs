using Core.Modules.HumanResources.Infrastructure.Persistence;
using Core.Modules.HumanResources.Domain.Entities;
using Core.Modules.HumanResources.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.HumanResources.Infrastructure.Contexts;

internal class HumanResourcesContext
    : DbContext, IHumanResourcesContext
{
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Collaborator> Collaborators { get; set; }
    public DbSet<Contract> Contracts { get; set; }
    public DbSet<ContributionYear> ContributionYears { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet<SocialLink> SocialLinks { get; set; }
    public DbSet<WorkHour> WorkHours { get; set; }
    public DbSet<State> States { get; init; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionStr = Environment.GetEnvironmentVariable("HUMAN_RESOURCES_POSTGRES_DATABASE");
            if (!string.IsNullOrWhiteSpace(connectionStr))
                optionsBuilder.UseNpgsql(connectionStr.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new AddressMappings());
        modelBuilder.ApplyConfiguration(new CollaboratorMappings());
        modelBuilder.ApplyConfiguration(new ContractMappings());
        modelBuilder.ApplyConfiguration(new ContributionYearMappings());
    }
}