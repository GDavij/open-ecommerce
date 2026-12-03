using System.Threading;
using System.Threading.Tasks;
using Core.Modules.Ordering.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Core.Modules.Ordering.Infrastructure.Persistence;

internal interface IOrderingContext
{
    DbSet<ShoppingCart> ShoppingCarts { get; set; }
    DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
    DbSet<Order> Orders { get; set; }
    DbSet<OrderItem> OrderItems { get; set; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
