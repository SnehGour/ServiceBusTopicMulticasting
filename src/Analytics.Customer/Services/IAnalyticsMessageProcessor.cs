using Shared.Events;

namespace Analytics.Customer.Services;

public interface IAnalyticsMessageProcessor
{
    Task ProcessAsync(OrderCreatedEvent order);
}
