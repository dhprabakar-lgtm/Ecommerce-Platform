using Orders.Api.Models.Domain;

namespace Orders.Api.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Order>> GetAllAsync(CancellationToken ct = default);
    Task<Order> CreateAsync(Order order, CancellationToken ct = default);
    Task UpdateAsync(Order order, CancellationToken ct = default);
    Task<bool> IdempotencyKeyExistsAsync(string key, CancellationToken ct = default);
    Task RecordIdempotencyAsync(string key, string commandType, CancellationToken ct = default);
}
