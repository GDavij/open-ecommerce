using Core.Modules.Finance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Modules.Finance.Infrastructure.Mappings;

internal class BudgetMappings : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.ToTable("Budgets");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Sector)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(b => b.Year).IsRequired();
        builder.Property(b => b.Month).IsRequired();

        builder.HasIndex(b => new { b.Sector, b.Year, b.Month })
            .IsUnique();

        builder.Property(b => b.AllocatedAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.SpentAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(b => b.CreatedAt).IsRequired();
        builder.Property(b => b.LastUpdate).IsRequired();

        builder.Ignore(b => b.AvailableAmount);
    }
}

internal class PurchaseAuthorizationMappings : IEntityTypeConfiguration<PurchaseAuthorization>
{
    public void Configure(EntityTypeBuilder<PurchaseAuthorization> builder)
    {
        builder.ToTable("PurchaseAuthorizations");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.RestockOrderId)
            .IsRequired();

        builder.HasIndex(p => p.RestockOrderId);

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.BuyingManagerName)
            .HasMaxLength(255);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.DenialReason)
            .HasMaxLength(1000);

        builder.Property(p => p.CreatedAt).IsRequired();
    }
}

internal class TaxSettlementGuideMappings : IEntityTypeConfiguration<TaxSettlementGuide>
{
    public void Configure(EntityTypeBuilder<TaxSettlementGuide> builder)
    {
        builder.ToTable("TaxSettlementGuides");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.GuideCode).HasMaxLength(40).IsRequired();
        builder.Property(g => g.TaxType).HasMaxLength(40).IsRequired();
        builder.Property(g => g.Description).HasMaxLength(300).IsRequired();
        builder.Property(g => g.CompetenceMonth).HasMaxLength(7).IsRequired();
        builder.Property(g => g.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(g => g.Status).HasMaxLength(20).IsRequired();
        builder.Property(g => g.AuthProtocol).HasMaxLength(80);
        builder.Property(g => g.DueDate).IsRequired();
        builder.Property(g => g.CreatedAt).IsRequired();
    }
}

internal class VendorInvoiceMappings : IEntityTypeConfiguration<VendorInvoice>
{
    public void Configure(EntityTypeBuilder<VendorInvoice> builder)
    {
        builder.ToTable("VendorInvoices");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.SupplierId).IsRequired();

        builder.Property(v => v.SupplierName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(v => v.InvoiceNumber)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(v => v.InvoiceNumber);

        builder.Property(v => v.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(v => v.IssueDate).IsRequired();
        builder.Property(v => v.DueDate).IsRequired();

        builder.Property(v => v.Status)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(v => v.PaymentReference)
            .HasMaxLength(255);

        builder.Property(v => v.CreatedAt).IsRequired();
    }
}
