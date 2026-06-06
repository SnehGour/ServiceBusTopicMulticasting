using Shared.Events;

namespace FoodDeliveryWithAzure.Services;

public interface IDeliveryMessageProcessor
{
    Task ProcessAsync(OrderCreatedEvent order);
}
