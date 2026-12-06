using System;
using Core.Modules.Audit.Infrastructure.Persistence;
using Core.Modules.Audit.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.Modules.Audit.Infrastructure.Contexts;

internal class AuditContext : DbContext, IAuditContext
{
    public DbSet<AuditLogEntry> AuditLogs { get; set; } = null!;

    public AuditContext()
    {
    }

    public AuditContext(DbContextOptions<AuditContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        if (!optionsBuilder.IsConfigured)
        {
            var connectionString = Environment.GetEnvironmentVariable("AUDIT_POSTGRES_DATABASE") ??
                "Host=localhost;Port=5432;Database=audit_db;Username=postgres;Password=postgres";
            optionsBuilder.UseNpgsql(connectionString.Replace("dev-postgres-db", "localhost"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AuditLogEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ModuleName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(150);
            entity.Property(e => e.ActorType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.DetailsJson).IsRequired();

            entity.HasIndex(e => e.TimestampUtc);
            entity.HasIndex(e => e.ModuleName);
            entity.HasIndex(e => e.Action);
            entity.HasIndex(e => e.ActorId);
        });
    }
}
