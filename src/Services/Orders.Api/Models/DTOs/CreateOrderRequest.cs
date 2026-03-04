namespace Orders.Api.Models.DTOs;

public record CreateOrderRequest
{
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string IdempotencyKey { get; init; } = string.Empty;
    public List<CreateOrderLineRequest> Items { get; init; } = [];
}

public record CreateOrderLineRequest
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}
