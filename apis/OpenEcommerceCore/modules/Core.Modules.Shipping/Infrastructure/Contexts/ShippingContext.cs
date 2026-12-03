using Core.Modules.Shipping.Infrastructure.Persistence;
using Core.Modules.Shipping.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Shipping.Infrastructure.Contexts;

public class ShippingContext : DbContext, IShippingContext
{
    public DbSet<Shipment> Shipments { get; set; } = null!;
    public DbSet<Waypoint> Waypoints { get; set; } = null!;
    public DbSet<Courier> Couriers { get; set; } = null!;
    public DbSet<DeliveryManifest> DeliveryManifests { get; set; } = null!;
    public DbSet<DeliveryManifestStop> DeliveryManifestStops { get; set; } = null!;
    public DbSet<LogisticsHub> LogisticsHubs { get; set; } = null!;
    public DbSet<DeviceSubscription> DeviceSubscriptions { get; set; } = null!;

    public ShippingContext(DbContextOptions<ShippingContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shipment>(b =>
        {
            b.ToTable("shipments");
            b.HasKey(s => s.Id);
            b.Property(s => s.TrackingNumber).IsRequired().HasMaxLength(32);
            b.Property(s => s.DeliveryVerificationCode).IsRequired().HasMaxLength(6);
            b.Property(s => s.FiscalAccessKey).HasMaxLength(44);
            b.Property(s => s.FiscalIntakeNotes).HasMaxLength(500);
            b.HasIndex(s => s.TrackingNumber).IsUnique();
            b.HasIndex(s => s.OrderId);

            b.OwnsOne(s => s.RecipientAddress, a =>
            {
                a.Property(p => p.Street).HasColumnName("recipient_street").HasMaxLength(150);
                a.Property(p => p.Number).HasColumnName("recipient_number").HasMaxLength(20);
                a.Property(p => p.Complement).HasColumnName("recipient_complement").HasMaxLength(50);
                a.Property(p => p.Neighborhood).HasColumnName("recipient_neighborhood").HasMaxLength(100);
                a.Property(p => p.City).HasColumnName("recipient_city").HasMaxLength(100);
                a.Property(p => p.State).HasColumnName("recipient_state").HasMaxLength(2);
                a.Property(p => p.PostalCode).HasColumnName("recipient_postal_code").HasMaxLength(20);
            });

            b.HasMany(s => s.Waypoints)
                .WithOne()
                .HasForeignKey(w => w.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Waypoint>(b =>
        {
            b.ToTable("shipment_waypoints");
            b.HasKey(w => w.Id);
            b.HasIndex(w => new { w.ShipmentId, w.RecordedAt });
        });

        modelBuilder.Entity<Courier>(b =>
        {
            b.ToTable("couriers");
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).IsRequired().HasMaxLength(150);
            b.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(30);
        });

        modelBuilder.Entity<DeliveryManifest>(b =>
        {
            b.ToTable("delivery_manifests");
            b.HasKey(m => m.Id);
            b.Property(m => m.ManifestNumber).IsRequired().HasMaxLength(32);
            b.HasIndex(m => m.ManifestNumber).IsUnique();
            b.HasIndex(m => m.CourierId);
            b.Property(m => m.Notes).HasMaxLength(500);

            b.HasMany(m => m.Stops)
                .WithOne()
                .HasForeignKey(s => s.ManifestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DeliveryManifestStop>(b =>
        {
            b.ToTable("delivery_manifest_stops");
            b.HasKey(s => s.Id);
            b.HasIndex(s => new { s.ManifestId, s.ShipmentId }).IsUnique();
        });

        modelBuilder.Entity<LogisticsHub>(b =>
        {
            b.ToTable("logistics_hubs");
            b.HasKey(h => h.Id);
            b.Property(h => h.Code).IsRequired().HasMaxLength(32);
            b.Property(h => h.Name).IsRequired().HasMaxLength(150);
            b.Property(h => h.Type).IsRequired().HasMaxLength(50);
            b.Property(h => h.Status).IsRequired().HasMaxLength(50);
            b.Property(h => h.Street).HasMaxLength(150);
            b.Property(h => h.City).HasMaxLength(100);
            b.Property(h => h.State).HasMaxLength(2);
            b.Property(h => h.PostalCode).HasMaxLength(20);
            b.HasIndex(h => h.Code).IsUnique();
        });

        modelBuilder.Entity<DeviceSubscription>(b =>
        {
            b.ToTable("device_subscriptions");
            b.HasKey(s => s.Id);
            b.Property(s => s.Endpoint).IsRequired().HasMaxLength(2048);
            b.Property(s => s.P256dh).IsRequired().HasMaxLength(255);
            b.Property(s => s.Auth).IsRequired().HasMaxLength(255);
            b.Property(s => s.TrackingNumber).IsRequired().HasMaxLength(32);
            b.HasIndex(s => new { s.TrackingNumber, s.Endpoint }).IsUnique();
        });
    }
}
