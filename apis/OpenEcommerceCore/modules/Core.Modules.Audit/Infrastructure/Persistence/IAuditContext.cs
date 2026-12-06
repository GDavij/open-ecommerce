using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Audit.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Core.Modules.Audit.Infrastructure.Persistence;

internal interface IAuditContext
{
    DbSet<AuditLogEntry> AuditLogs { get; set; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
