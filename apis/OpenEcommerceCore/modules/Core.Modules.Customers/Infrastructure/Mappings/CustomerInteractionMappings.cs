using Core.Modules.Customers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Modules.Customers.Infrastructure.Mappings;

internal class CustomerInteractionMappings : IEntityTypeConfiguration<CustomerInteraction>
{
    public void Configure(EntityTypeBuilder<CustomerInteraction> builder)
    {
        builder.ToTable("CustomerInteractions");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.CustomerId)
            .IsRequired();

        builder.Property(i => i.StaffName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(i => i.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(i => i.Notes)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(i => i.CreatedAt)
            .IsRequired();
    }
}
