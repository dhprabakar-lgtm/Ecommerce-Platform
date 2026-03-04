using CatLog.Api.Data;
using CatLog.Api.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace CatLog.Api.Repositories;

public interface ICatLogRepository
{
    Task<List<OrderSummaryView>> GetAllAsync(CancellationToken ct = default);
    Task<OrderSummaryView?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task UpsertAsync(OrderSummaryView view, CancellationToken ct = default);
}

public class CatLogRepository : ICatLogRepository
{
    private readonly CatLogDbContext _context;
    public CatLogRepository(CatLogDbContext context) => _context = context;

    public Task<List<OrderSummaryView>> GetAllAsync(CancellationToken ct = default)
        => _context.OrderSummaries.AsNoTracking().OrderByDescending(o => o.CreatedAt).ToListAsync(ct);

    public Task<OrderSummaryView?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
        => _context.OrderSummaries.FirstOrDefaultAsync(o => o.OrderId == orderId, ct);

    public async Task UpsertAsync(OrderSummaryView view, CancellationToken ct = default)
    {
        var existing = await GetByOrderIdAsync(view.OrderId, ct);
        if (existing != null)
        {
            existing.CustomerName = view.CustomerName;
            existing.ItemsCount = view.ItemsCount;
            existing.OrderStatus = view.OrderStatus;
            existing.TotalAmount = view.TotalAmount;
            existing.LastUpdated = DateTime.UtcNow;
            _context.OrderSummaries.Update(existing);
        }
        else
        {
            _context.OrderSummaries.Add(view);
        }
        await _context.SaveChangesAsync(ct);
    }
}
