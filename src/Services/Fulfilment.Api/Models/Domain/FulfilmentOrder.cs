using Core;

namespace Fulfilment.Api.Models.Domain;

public class FulfilmentOrder : BaseEntity
{
    public Guid OrderId { get; set; }
    public FulfilmentStatus Status { get; set; } = FulfilmentStatus.Pending;
    public string? TrackingNumber { get; set; }

    private readonly List<FulfilmentLine> _lines = [];
    public IReadOnlyCollection<FulfilmentLine> Lines => _lines.AsReadOnly();

    public void AddLine(Guid productId, int quantity)
    {
        _lines.Add(new FulfilmentLine
        {
            FulfilmentOrderId = Id,
            ProductId = productId,
            Quantity = quantity
        });
    }

    public void MarkAsReserved() => Status = FulfilmentStatus.Reserved;
    public void MarkAsPicked() => Status = FulfilmentStatus.Picked;
    public void MarkAsShipped(string trackingNumber)
    {
        Status = FulfilmentStatus.Shipped;
        TrackingNumber = trackingNumber;
    }
}

public class FulfilmentLine : BaseEntity
{
    public Guid FulfilmentOrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public FulfilmentOrder FulfilmentOrder { get; set; } = null!;
}

public enum FulfilmentStatus
{
    Pending = 0,
    Reserved = 1,
    Picked = 2,
    Packed = 3,
    Shipped = 4,
    Delivered = 5,
    Failed = 6
}
