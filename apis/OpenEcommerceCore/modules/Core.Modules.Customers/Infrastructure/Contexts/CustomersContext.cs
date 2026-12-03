using System;
using Core.Modules.Customers.Infrastructure.Persistence;
using Core.Modules.Customers.Domain.Entities;
using Core.Modules.Customers.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Customers.Infrastructure.Contexts;

internal class CustomersContext : DbContext, ICustomersContext
{
    public DbSet<Customer> Customers { get; set; } = default!;
    public DbSet<CustomerAddress> Addresses { get; set; } = default!;
    public DbSet<CustomerInteraction> Interactions { get; set; } = default!;

    public CustomersContext()
    {
    }

    public CustomersContext(DbContextOptions<CustomersContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = Environment.GetEnvironmentVariable("CUSTOMERS_POSTGRES_DATABASE")
                                   ?? Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
                                   ?? Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE");
            if (!string.IsNullOrEmpty(connectionString))
                optionsBuilder.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new CustomerMappings());
        modelBuilder.ApplyConfiguration(new CustomerAddressMappings());
        modelBuilder.ApplyConfiguration(new CustomerInteractionMappings());
    }
}
