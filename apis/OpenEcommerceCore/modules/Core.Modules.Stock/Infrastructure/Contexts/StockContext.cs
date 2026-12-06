using Core.Modules.Stock.Infrastructure.Persistence;
using Core.Modules.Stock.Domain.Entities;
using Core.Modules.Stock.Domain.Entities.Product;
using Core.Modules.Stock.Domain.Entities.Demands;
using Core.Modules.Stock.Domain.Entities.Product.ProductDetails;
using Core.Modules.Stock.Domain.Entities.RestockOrder;
using Core.Modules.Stock.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Stock.Infrastructure.Contexts;

internal class StockContext
    : DbContext, IStockContext
{
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Collaborator> Collaborators { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<MeasureUnit> MeasureUnits { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<MeasurementDetail> Products_MeasureDetails { get; set; }
    public DbSet<TechnicalDetail> Products_TechnicalDetails { get; set; }
    public DbSet<OtherDetail> Products_OtherDetails { get; set; }
    public DbSet<ProductRestockDemand> ProductRestockOrders { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<ProductTag> ProductTags { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<RestockOrder> RestockOrders { get; set; }
    public DbSet<RestockOrderItem> RestockOrderItems { get; set; }
    public DbSet<RestockOrderMessage> RestockOrderMessages { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = Environment.GetEnvironmentVariable("STOCK_POSTGRES_DATABASE")
                ?? Environment.GetEnvironmentVariable("USER_ACCESS_POSTGRES_DATABASE")
                ?? "Host=localhost;Port=5432;Database=stock;Username=postgres;Password=secure_pwd";
            optionsBuilder.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new BrandMappings());
        modelBuilder.ApplyConfiguration(new CollaboratorMappings());
        modelBuilder.ApplyConfiguration(new DemandMessageMappings());
        modelBuilder.ApplyConfiguration(new MeasureUnitMappings());
        modelBuilder.ApplyConfiguration(new ProductImageMappings());
        modelBuilder.ApplyConfiguration(new ProductMappings());
        modelBuilder.ApplyConfiguration(new Product_MeasureDetailMappings());
        modelBuilder.ApplyConfiguration(new Product_TechnicalDetailMappings());
        modelBuilder.ApplyConfiguration(new Product_OtherDetailMappings());
        modelBuilder.ApplyConfiguration(new ProductRestockDemandMappings());
        modelBuilder.ApplyConfiguration(new ProductTagMappings());
        modelBuilder.ApplyConfiguration(new SupplierMappings());
        modelBuilder.ApplyConfiguration(new AddressMappings());

        modelBuilder.Entity<RestockOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SupplierId).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.TotalExpectedCost).HasPrecision(18, 2);
            entity.HasMany(e => e.Items)
                .WithOne()
                .HasForeignKey(i => i.RestockOrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.Messages)
                .WithOne()
                .HasForeignKey(m => m.RestockOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RestockOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductId).IsRequired();
            entity.Property(e => e.Quantity).IsRequired();
            entity.Property(e => e.ExpectedUnitCost).HasPrecision(18, 2);
        });

        modelBuilder.Entity<RestockOrderMessage>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CollaboratorId).IsRequired();
            entity.Property(e => e.Sector).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Content).IsRequired().HasMaxLength(2000);
        });
    }
}