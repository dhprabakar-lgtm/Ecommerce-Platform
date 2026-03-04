using Fulfilment.Api.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Fulfilment.Api.Data;

public class FulfilmentDbContext : DbContext
{
    public FulfilmentDbContext(DbContextOptions<FulfilmentDbContext> options) : base(options) { }

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<FulfilmentOrder> FulfilmentOrders => Set<FulfilmentOrder>();
    public DbSet<FulfilmentLine> FulfilmentLines => Set<FulfilmentLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.HasIndex(i => i.ProductId).IsUnique();
            entity.Property(i => i.ProductName).IsRequired().HasMaxLength(300);
            entity.Property(i => i.RowVersion).IsRowVersion();
            entity.Ignore(i => i.QuantityAvailable);
        });

        modelBuilder.Entity<FulfilmentOrder>(entity =>
        {
            entity.HasKey(f => f.Id);
            entity.HasIndex(f => f.OrderId);
            entity.Property(f => f.RowVersion).IsRowVersion();
            entity.HasMany(f => f.Lines)
                  .WithOne(l => l.FulfilmentOrder)
                  .HasForeignKey(l => l.FulfilmentOrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FulfilmentLine>(entity =>
        {
            entity.HasKey(l => l.Id);
        });
    }
}
