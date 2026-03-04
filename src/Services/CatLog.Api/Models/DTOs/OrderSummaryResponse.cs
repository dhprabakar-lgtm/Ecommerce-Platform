namespace CatLog.Api.Models.DTOs;

public record OrderSummaryResponse
{
    public Guid OrderId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public int ItemsCount { get; init; }
    public string OrderStatus { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public DateTime CreatedAt { get; init; }
}
