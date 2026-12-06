using System;
using Core.Modules.Finance.Infrastructure.Persistence;
using Core.Modules.Finance.Domain.Entities;
using Core.Modules.Finance.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Finance.Infrastructure.Contexts;

internal class FinanceContext : DbContext, IFinanceContext
{
    public DbSet<Budget> Budgets { get; set; } = default!;
    public DbSet<PurchaseAuthorization> PurchaseAuthorizations { get; set; } = default!;
    public DbSet<VendorInvoice> VendorInvoices { get; set; } = default!;
    public DbSet<TaxSettlementGuide> TaxSettlementGuides { get; set; } = default!;

    public FinanceContext()
    {
    }

    public FinanceContext(DbContextOptions<FinanceContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = Environment.GetEnvironmentVariable("FINANCE_POSTGRES_DATABASE")
                                   ?? Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
                                   ?? Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE")
                                   ?? "Host=localhost;Port=5432;Database=finance_db;Username=postgres;Password=secure_pwd";
            optionsBuilder.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new BudgetMappings());
        modelBuilder.ApplyConfiguration(new PurchaseAuthorizationMappings());
        modelBuilder.ApplyConfiguration(new VendorInvoiceMappings());
        modelBuilder.ApplyConfiguration(new TaxSettlementGuideMappings());
    }
}
