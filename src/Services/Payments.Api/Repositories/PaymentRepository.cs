using Microsoft.EntityFrameworkCore;
using Payments.Api.Data;
using Payments.Api.Models.Domain;

namespace Payments.Api.Repositories;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<Payment> CreateAsync(Payment payment, CancellationToken ct = default);
    Task UpdateAsync(Payment payment, CancellationToken ct = default);
    Task<bool> IdempotencyKeyExistsAsync(string key, CancellationToken ct = default);
}

public class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _context;

    public PaymentRepository(PaymentDbContext context) => _context = context;

    public Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Payments.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<Payment?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
        => _context.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId, ct);

    public async Task<Payment> CreateAsync(Payment payment, CancellationToken ct = default)
    {
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync(ct);
        return payment;
    }

    public async Task UpdateAsync(Payment payment, CancellationToken ct = default)
    {
        payment.UpdatedAt = DateTime.UtcNow;
        _context.Payments.Update(payment);
        await _context.SaveChangesAsync(ct);
    }

    public Task<bool> IdempotencyKeyExistsAsync(string key, CancellationToken ct = default)
        => _context.Payments.AnyAsync(p => p.IdempotencyKey == key, ct);
}
