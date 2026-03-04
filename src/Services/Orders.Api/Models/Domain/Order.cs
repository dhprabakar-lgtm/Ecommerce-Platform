using Core;

namespace Orders.Api.Models.Domain;

public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public string? IdempotencyKey { get; set; }
    public string? CorrelationId { get; set; }

    private readonly List<OrderLine> _orderLines = [];
    public IReadOnlyCollection<OrderLine> OrderLines => _orderLines.AsReadOnly();

    public void AddLine(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        _orderLines.Add(new OrderLine
        {
            OrderId = Id,
            ProductId = productId,
            ProductName = productName,
            Quantity = quantity,
            UnitPrice = unitPrice
        });
        RecalculateTotal();
    }

    public void MarkAsPaid() => Status = OrderStatus.Paid;
    public void MarkAsFulfilled() => Status = OrderStatus.Fulfilled;
    public void Cancel() => Status = OrderStatus.Cancelled;

    private void RecalculateTotal()
    {
        TotalAmount = _orderLines.Sum(l => l.Quantity * l.UnitPrice);
    }
}

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Paid = 2,
    Fulfilled = 3,
    Shipped = 4,
    Cancelled = 5
}
