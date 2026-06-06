using Shared.Events;    

namespace Order.Api.Services;

public interface IServiceBusPublisher
{
    Task PublishAsync(OrderCreatedEvent orderEvent);
}