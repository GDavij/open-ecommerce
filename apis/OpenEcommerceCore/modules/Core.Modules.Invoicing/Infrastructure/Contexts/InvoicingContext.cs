using Core.Modules.Invoicing.Infrastructure.Persistence;
using Core.Modules.Invoicing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Invoicing.Infrastructure.Contexts;

public class InvoicingContext : DbContext, IInvoicingContext
{
    public DbSet<FiscalInvoice> FiscalInvoices { get; set; } = null!;
    public DbSet<FiscalInvoiceItem> FiscalInvoiceItems { get; set; } = null!;
    public DbSet<StateTaxRate> StateTaxRates { get; set; } = null!;
    public DbSet<FiscalAudit> FiscalAudits { get; set; } = null!;
    public DbSet<ShipperReceiverFiscalValidation> ShipperReceiverFiscalValidations { get; set; } = null!;

    public InvoicingContext(DbContextOptions<InvoicingContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FiscalInvoice>(b =>
        {
            b.ToTable("fiscal_invoices");
            b.HasKey(i => i.Id);
            b.Property(i => i.AccessKey).IsRequired().HasMaxLength(44);
            b.HasIndex(i => i.AccessKey).IsUnique();
            b.HasIndex(i => i.OrderId);
            b.HasIndex(i => i.InvoiceNumber);

            b.Property(i => i.OriginState).IsRequired().HasMaxLength(2);
            b.Property(i => i.DestinationState).IsRequired().HasMaxLength(2);
            b.Property(i => i.CustomerTaxId).IsRequired().HasMaxLength(20);
            b.Property(i => i.CustomerName).IsRequired().HasMaxLength(200);

            b.OwnsOne(i => i.TaxBreakdown, t =>
            {
                t.Property(x => x.IcmsTotal).HasColumnName("tax_icms_total").HasPrecision(18, 2);
                t.Property(x => x.PisTotal).HasColumnName("tax_pis_total").HasPrecision(18, 2);
                t.Property(x => x.CofinsTotal).HasColumnName("tax_cofins_total").HasPrecision(18, 2);
                t.Property(x => x.DifalTotal).HasColumnName("tax_difal_total").HasPrecision(18, 2);
                t.Property(x => x.EffectiveRate).HasColumnName("tax_effective_rate").HasPrecision(18, 4);
            });

            b.HasMany(i => i.Items)
                .WithOne()
                .HasForeignKey(item => item.FiscalInvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FiscalInvoiceItem>(b =>
        {
            b.ToTable("fiscal_invoice_items");
            b.HasKey(item => item.Id);
            b.Property(item => item.ProductName).IsRequired().HasMaxLength(200);
            b.Property(item => item.Ncm).IsRequired().HasMaxLength(10);
            b.Property(item => item.UnitPrice).HasPrecision(18, 2);
            b.Property(item => item.TotalPrice).HasPrecision(18, 2);
            b.Property(item => item.IcmsRate).HasPrecision(18, 2);
            b.Property(item => item.IcmsAmount).HasPrecision(18, 2);
            b.Property(item => item.PisRate).HasPrecision(18, 2);
            b.Property(item => item.PisAmount).HasPrecision(18, 2);
            b.Property(item => item.CofinsRate).HasPrecision(18, 2);
            b.Property(item => item.CofinsAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<StateTaxRate>(b =>
        {
            b.ToTable("state_tax_rates");
            b.HasKey(r => r.Id);
            b.Property(r => r.StateCode).IsRequired().HasMaxLength(2);
            b.HasIndex(r => new { r.StateCode, r.EffectiveYear }).IsUnique();
            b.Property(r => r.StandardIcmsRate).HasPrecision(18, 2);
            b.Property(r => r.InterstateRate).HasPrecision(18, 2);
            b.Property(r => r.FecpRate).HasPrecision(18, 2);
            b.Property(r => r.PisRate).HasPrecision(18, 2);
            b.Property(r => r.CofinsRate).HasPrecision(18, 2);
        });

        modelBuilder.Entity<FiscalAudit>(b =>
        {
            b.ToTable("fiscal_audits");
            b.HasKey(a => a.Id);
            b.HasIndex(a => a.FiscalInvoiceId);
            b.Property(a => a.ProviderName).IsRequired().HasMaxLength(100);
            b.Property(a => a.DocumentType).IsRequired().HasMaxLength(50);
            b.Property(a => a.AccessKeyExtracted).HasMaxLength(44);
            b.Property(a => a.TotalAmountExtracted).HasPrecision(18, 2);
            b.Property(a => a.TotalTaxExtracted).HasPrecision(18, 2);
            b.Property(a => a.IcmsExtracted).HasPrecision(18, 2);
            b.Property(a => a.PisExtracted).HasPrecision(18, 2);
            b.Property(a => a.CofinsExtracted).HasPrecision(18, 2);
            b.Property(a => a.ConfidenceScore).HasPrecision(5, 4);
            b.Property(a => a.DiscrepancyNotes).HasMaxLength(1000);
        });

        modelBuilder.Entity<ShipperReceiverFiscalValidation>(b =>
        {
            b.ToTable("shipper_receiver_fiscal_validations");
            b.HasKey(v => v.Id);
            b.Property(v => v.ShipperTaxId).IsRequired().HasMaxLength(20);
            b.Property(v => v.ReceiverTaxId).IsRequired().HasMaxLength(20);
            b.Property(v => v.OriginState).IsRequired().HasMaxLength(2);
            b.Property(v => v.DestinationState).IsRequired().HasMaxLength(2);
            b.Property(v => v.DeclaredValue).HasPrecision(18, 2);
            b.Property(v => v.ConsistencyScore).HasPrecision(5, 4);
            b.Property(v => v.RiskLevel).IsRequired().HasMaxLength(50);
            b.Property(v => v.RecommendedCfop).HasMaxLength(10);
            b.Property(v => v.DiscrepancyFlags).HasMaxLength(1000);
            b.Property(v => v.SimulatedAccessKey).HasMaxLength(44);
        });
    }
}
