using Microsoft.EntityFrameworkCore;
using Payments.Api.Models.Domain;

namespace Payments.Api.Data;

public class PaymentDbContext : DbContext
{
    public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Amount).HasPrecision(18, 2);
            entity.Property(p => p.PaymentMethod).IsRequired().HasMaxLength(50);
            entity.Property(p => p.TransactionReference).HasMaxLength(200);
            entity.Property(p => p.IdempotencyKey).HasMaxLength(100);
            entity.HasIndex(p => p.IdempotencyKey).IsUnique().HasFilter("[IdempotencyKey] IS NOT NULL");
            entity.HasIndex(p => p.OrderId);
            entity.Property(p => p.RowVersion).IsRowVersion();
        });
    }
}
