using Shared.Events;

namespace Analytics.Customer.Services;

public class AnalyticsMessageProcessor : IAnalyticsMessageProcessor
{
    public Task ProcessAsync(OrderCreatedEvent order)
    {
        Console.WriteLine($"[ANALYTICS] Processing Order");

        Console.WriteLine($"[ANALYTICS] OrderId: {order.OrderId}");

        Console.WriteLine($"[ANALYTICS] CustomerId: {order.CustomerId}");

        Console.WriteLine($"[ANALYTICS] Revenue: {order.TotalAmount} {order.Currency}");

        Console.WriteLine($"[ANALYTICS] CorrelationId: {order.CorrelationId}");

        return Task.CompletedTask;
    }
}
