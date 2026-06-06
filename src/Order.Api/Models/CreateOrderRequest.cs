namespace Order.Api.Models;

public class CreateOrderRequest
{
    public string CustomerId { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }
}