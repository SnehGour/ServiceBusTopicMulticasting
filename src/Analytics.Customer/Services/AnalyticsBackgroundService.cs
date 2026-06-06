using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Shared.Events;

namespace Analytics.Customer.Services;

public class AnalyticsBackgroundService : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly IServiceScopeFactory _scopeFactory;

    private ServiceBusProcessor? _processor;

    public AnalyticsBackgroundService(ServiceBusClient client, IServiceScopeFactory scopeFactory)
    {
        _client = client;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _processor = _client.CreateProcessor(
            topicName: "orders-topic",
            subscriptionName: "analytics-subscription"
        );

        _processor.ProcessMessageAsync += ProcessMessageAsync;

        _processor.ProcessErrorAsync += ProcessErrorAsync;

        await _processor.StartProcessingAsync(stoppingToken);

        Console.WriteLine("Analytics Consumer Started");
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        try
        {
            string body = args.Message.Body.ToString();

            var order = JsonSerializer.Deserialize<OrderCreatedEvent>(body);

            if (order is null)
            {
                throw new Exception("Unable to deserialize OrderCreatedEvent");
            }

            using IServiceScope scope = _scopeFactory.CreateScope();

            var processor = scope.ServiceProvider.GetRequiredService<IAnalyticsMessageProcessor>();

            await processor.ProcessAsync(order);

            await args.CompleteMessageAsync(args.Message);

            Console.WriteLine($"Analytics completed message: {args.Message.MessageId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);

            await args.AbandonMessageAsync(args.Message);
        }
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        Console.WriteLine($"Analytics Error: {args.Exception.Message}");

        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_processor is not null)
        {
            await _processor.StopProcessingAsync(cancellationToken);

            await _processor.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}
