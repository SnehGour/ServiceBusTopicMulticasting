using Shared.Events;

namespace FoodDeliveryWithAzure.Services;

public class DeliveryMessageProcessor : IDeliveryMessageProcessor
{
    public Task ProcessAsync(OrderCreatedEvent order)
    {
        Console.WriteLine($"[DELIVERY] Order Received: {order.OrderId}");

        if (order.TotalAmount < 500)
        {
            Console.WriteLine("[DELIVERY] Invalid order amount");

            throw new Exception("Order amount must be at least 500");
        }
        Console.WriteLine($"[DELIVERY] Creating shipment");

        Console.WriteLine($"[DELIVERY] Customer: {order.CustomerId}");

        return Task.CompletedTask;
    }
}
