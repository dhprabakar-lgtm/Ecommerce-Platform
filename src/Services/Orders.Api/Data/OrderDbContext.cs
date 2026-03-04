using Microsoft.EntityFrameworkCore;
using Orders.Api.Models.Domain;

namespace Orders.Api.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Order aggregate configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.CustomerName).IsRequired().HasMaxLength(200);
            entity.Property(o => o.TotalAmount).HasPrecision(18, 2);
            entity.Property(o => o.IdempotencyKey).HasMaxLength(100);
            entity.HasIndex(o => o.IdempotencyKey).IsUnique().HasFilter("[IdempotencyKey] IS NOT NULL");
            entity.Property(o => o.RowVersion).IsRowVersion();

            entity.HasMany(o => o.OrderLines)
                  .WithOne(ol => ol.Order)
                  .HasForeignKey(ol => ol.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderLine configuration
        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.HasKey(ol => ol.Id);
            entity.Property(ol => ol.ProductName).IsRequired().HasMaxLength(300);
            entity.Property(ol => ol.UnitPrice).HasPrecision(18, 2);
            entity.Ignore(ol => ol.LineTotal);
        });

        // Idempotency configuration
        modelBuilder.Entity<IdempotencyRecord>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Key).IsRequired().HasMaxLength(100);
            entity.HasIndex(i => i.Key).IsUnique();
        });
    }
}
