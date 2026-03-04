namespace CatLog.Api.Models.Domain;

/// <summary>
/// Read-model projection — denormalized from Order events.
/// In production, this would be stored in Cosmos DB or Redis.
/// </summary>
public class OrderSummaryView
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}
