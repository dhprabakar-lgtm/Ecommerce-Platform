using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Models.Domain;

namespace Orders.Api.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _context;

    public OrderRepository(OrderDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o => o.OrderLines)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public async Task<List<Order>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Orders
            .Include(o => o.OrderLines)
            .AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<Order> CreateAsync(Order order, CancellationToken ct = default)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync(ct);
        return order;
    }

    public async Task UpdateAsync(Order order, CancellationToken ct = default)
    {
        order.UpdatedAt = DateTime.UtcNow;
        _context.Orders.Update(order);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> IdempotencyKeyExistsAsync(string key, CancellationToken ct = default)
    {
        return await _context.IdempotencyRecords
            .AnyAsync(i => i.Key == key, ct);
    }

    public async Task RecordIdempotencyAsync(string key, string commandType, CancellationToken ct = default)
    {
        _context.IdempotencyRecords.Add(new IdempotencyRecord
        {
            Key = key,
            CommandType = commandType
        });
        await _context.SaveChangesAsync(ct);
    }
}
