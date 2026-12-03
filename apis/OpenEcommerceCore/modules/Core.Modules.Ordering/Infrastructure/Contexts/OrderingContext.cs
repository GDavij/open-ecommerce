using System;
using Core.Modules.Ordering.Infrastructure.Persistence;
using Core.Modules.Ordering.Domain.Entities;
using Core.Modules.Ordering.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Ordering.Infrastructure.Contexts;

internal class OrderingContext : DbContext, IOrderingContext
{
    public DbSet<ShoppingCart> ShoppingCarts { get; set; } = default!;
    public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; } = default!;
    public DbSet<Order> Orders { get; set; } = default!;
    public DbSet<OrderItem> OrderItems { get; set; } = default!;

    public OrderingContext()
    {
    }

    public OrderingContext(DbContextOptions<OrderingContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = Environment.GetEnvironmentVariable("ORDERING_POSTGRES_DATABASE")
                                   ?? Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
                                   ?? Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE")
                                   ?? "Host=localhost;Port=5432;Database=ordering_db;Username=postgres;Password=secure_pwd";
            optionsBuilder.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ShoppingCartMappings());
        modelBuilder.ApplyConfiguration(new ShoppingCartItemMappings());
        modelBuilder.ApplyConfiguration(new OrderMappings());
        modelBuilder.ApplyConfiguration(new OrderItemMappings());
    }
}
