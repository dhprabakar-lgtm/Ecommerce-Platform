namespace EventBus.Events;

public class InventoryReservedEvent : IntegrationEvent
{
    public Guid OrderId { get; set; }
    public Guid FulfilmentId { get; set; }
    public List<ReservedItem> ReservedItems { get; set; } = [];
}

public class ReservedItem
{
    public Guid ProductId { get; set; }
    public int QuantityReserved { get; set; }
}

public class InventoryReservationFailedEvent : IntegrationEvent
{
    public Guid OrderId { get; set; }
    public string Reason { get; set; } = string.Empty;
}
