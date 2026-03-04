using CatLog.Api.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CatLog.Api.Data;

/// <summary>
/// In production, this would be replaced with a Cosmos DB or Redis client.
/// Using EF Core in-memory as a local equivalent for the non-relational read store.
/// </summary>
public class CatLogDbContext : DbContext
{
    public CatLogDbContext(DbContextOptions<CatLogDbContext> options) : base(options) { }

    public DbSet<OrderSummaryView> OrderSummaries => Set<OrderSummaryView>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrderSummaryView>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.HasIndex(o => o.OrderId).IsUnique();
            entity.Property(o => o.CustomerName).HasMaxLength(200);
        });
    }
}
