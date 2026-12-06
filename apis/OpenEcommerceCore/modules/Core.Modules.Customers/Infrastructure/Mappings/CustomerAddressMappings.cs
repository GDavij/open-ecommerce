using Core.Modules.Customers.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Modules.Customers.Infrastructure.Mappings;

internal class CustomerAddressMappings : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CustomerAddresses");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.CustomerId)
            .IsRequired();

        builder.Property(a => a.Type)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(a => a.Street)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(a => a.Neighbourhood)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(a => a.State)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(a => a.ZipCode)
            .IsRequired();

        builder.Property(a => a.IsDefault)
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .IsRequired();
    }
}
