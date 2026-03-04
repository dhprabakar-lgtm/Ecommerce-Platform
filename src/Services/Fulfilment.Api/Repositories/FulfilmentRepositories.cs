using Fulfilment.Api.Data;
using Fulfilment.Api.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace Fulfilment.Api.Repositories;

public interface IInventoryRepository
{
    Task<InventoryItem?> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
    Task<List<InventoryItem>> GetAllAsync(CancellationToken ct = default);
    Task UpdateAsync(InventoryItem item, CancellationToken ct = default);
}

public interface IFulfilmentRepository
{
    Task<FulfilmentOrder?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<FulfilmentOrder> CreateAsync(FulfilmentOrder order, CancellationToken ct = default);
    Task UpdateAsync(FulfilmentOrder order, CancellationToken ct = default);
}

public class InventoryRepository : IInventoryRepository
{
    private readonly FulfilmentDbContext _context;
    public InventoryRepository(FulfilmentDbContext context) => _context = context;

    public Task<InventoryItem?> GetByProductIdAsync(Guid productId, CancellationToken ct = default)
        => _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId, ct);

    public Task<List<InventoryItem>> GetAllAsync(CancellationToken ct = default)
        => _context.InventoryItems.AsNoTracking().ToListAsync(ct);

    public async Task UpdateAsync(InventoryItem item, CancellationToken ct = default)
    {
        item.UpdatedAt = DateTime.UtcNow;
        _context.InventoryItems.Update(item);
        await _context.SaveChangesAsync(ct);
    }
}

public class FulfilmentRepository : IFulfilmentRepository
{
    private readonly FulfilmentDbContext _context;
    public FulfilmentRepository(FulfilmentDbContext context) => _context = context;

    public Task<FulfilmentOrder?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
        => _context.FulfilmentOrders.Include(f => f.Lines).FirstOrDefaultAsync(f => f.OrderId == orderId, ct);

    public async Task<FulfilmentOrder> CreateAsync(FulfilmentOrder order, CancellationToken ct = default)
    {
        _context.FulfilmentOrders.Add(order);
        await _context.SaveChangesAsync(ct);
        return order;
    }

    public async Task UpdateAsync(FulfilmentOrder order, CancellationToken ct = default)
    {
        order.UpdatedAt = DateTime.UtcNow;
        _context.FulfilmentOrders.Update(order);
        await _context.SaveChangesAsync(ct);
    }
}
