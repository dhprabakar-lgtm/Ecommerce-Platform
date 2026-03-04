namespace Fulfilment.Api.Models.DTOs;

public record ReserveInventoryRequest
{
    public Guid OrderId { get; init; }
    public List<ReserveItemRequest> Items { get; init; } = [];
}

public record ReserveItemRequest
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}

public record FulfilmentResponse
{
    public Guid Id { get; init; }
    public Guid OrderId { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? TrackingNumber { get; init; }
    public DateTime CreatedAt { get; init; }
    public List<FulfilmentLineResponse> Lines { get; init; } = [];
}

public record FulfilmentLineResponse
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}

public record InventoryItemResponse
{
    public Guid Id { get; init; }
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int QuantityOnHand { get; init; }
    public int QuantityReserved { get; init; }
    public int QuantityAvailable { get; init; }
}
