using Shared.Events;

namespace Billing.Api.Services;

public interface IBillingMessageProcessor
{
    Task ProcessAsync(OrderCreatedEvent order);
}