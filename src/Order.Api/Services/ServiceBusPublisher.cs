using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Shared.Constants;
using Shared.Events;

namespace Order.Api.Services;

public class ServiceBusPublisher : IServiceBusPublisher
{
    private readonly ServiceBusClient _client;

    public ServiceBusPublisher(ServiceBusClient client)
    {
        _client = client;
    }

    public async Task PublishAsync(OrderCreatedEvent orderEvent)
    {
        ServiceBusSender sender = _client.CreateSender(ServiceBusConstants.TopicName);

        string payload = JsonSerializer.Serialize(orderEvent);

        ServiceBusMessage message = new ServiceBusMessage(payload);

        // Duplicate Detection
        message.MessageId = orderEvent.OrderId;

        message.CorrelationId = orderEvent.CorrelationId;

        await sender.SendMessageAsync(message);

        Console.WriteLine($"Published Order {orderEvent.OrderId}");
    }
}
