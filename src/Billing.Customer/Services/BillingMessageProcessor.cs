using Shared.Events;

namespace Billing.Api.Services;

public class BillingMessageProcessor : IBillingMessageProcessor
{
    public Task ProcessAsync(OrderCreatedEvent order)
    {
        Console.WriteLine($"Billing Processing Order {order.OrderId}");

        Console.WriteLine($"Customer: {order.CustomerId}");

        Console.WriteLine($"Amount: {order.TotalAmount}");

        return Task.CompletedTask;
    }
}
