using Core;

namespace Fulfilment.Api.Models.Domain;

public class InventoryItem : BaseEntity
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public int QuantityReserved { get; set; }
    public int QuantityAvailable => QuantityOnHand - QuantityReserved;

    public bool CanReserve(int quantity) => QuantityAvailable >= quantity;

    public void Reserve(int quantity)
    {
        if (!CanReserve(quantity))
            throw new InvalidOperationException($"Insufficient inventory for product {ProductId}. Available: {QuantityAvailable}, Requested: {quantity}");
        QuantityReserved += quantity;
    }

    public void ReleaseReservation(int quantity)
    {
        QuantityReserved = Math.Max(0, QuantityReserved - quantity);
    }
}
