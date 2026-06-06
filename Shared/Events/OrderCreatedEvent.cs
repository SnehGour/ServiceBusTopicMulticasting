namespace Shared.Events;
public class OrderItem
{
    public string ProductId { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
public class OrderCreatedEvent
{
    public Guid EventId { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public string OrderId { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string Currency { get; set; } = "INR";

    public List<OrderItem> Items { get; set; } = [];

    public string CorrelationId { get; set; } = string.Empty;
}