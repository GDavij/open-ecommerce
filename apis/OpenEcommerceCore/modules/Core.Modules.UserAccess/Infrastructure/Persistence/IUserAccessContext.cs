using Core.Modules.UserAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Internal;

namespace Core.Modules.UserAccess.Infrastructure.Persistence;

internal interface IUserAccessContext
{
    DbSet<Client> Clients { get; set; }
    DbSet<Collaborator> Collaborators { get; set; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}