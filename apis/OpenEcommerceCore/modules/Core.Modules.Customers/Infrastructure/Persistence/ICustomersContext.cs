using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Customers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Core.Modules.Customers.Infrastructure.Persistence;

internal interface ICustomersContext
{
    DbSet<Customer> Customers { get; set; }
    DbSet<CustomerAddress> Addresses { get; set; }
    DbSet<CustomerInteraction> Interactions { get; set; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
