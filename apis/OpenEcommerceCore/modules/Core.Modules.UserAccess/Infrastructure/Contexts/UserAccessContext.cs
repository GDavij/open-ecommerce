using Core.Modules.UserAccess.Infrastructure.Persistence;
using Core.Modules.UserAccess.Domain.Entities;
using Core.Modules.UserAccess.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.UserAccess.Infrastructure.Contexts;

internal class UserAccessContext
: DbContext, IUserAccessContext
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Collaborator> Collaborators { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE");
            if (!string.IsNullOrWhiteSpace(connectionString))
                optionsBuilder.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ClientMappings());
        modelBuilder.ApplyConfiguration(new CollaboratorMappings());
    }
}