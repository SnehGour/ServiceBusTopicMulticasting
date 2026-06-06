using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Shared.Events;

namespace Billing.Api.Services;

public class BillingBackgroundService : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly IServiceScopeFactory _scopeFactory;

    private ServiceBusProcessor? _serviceBusProcessor;

    public BillingBackgroundService(ServiceBusClient client, IServiceScopeFactory scopeFactory)
    {
        _client = client;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _serviceBusProcessor = _client.CreateProcessor("orders-topic", "billing-subscription");

        _serviceBusProcessor.ProcessMessageAsync += ProcessMessageAsync;

        _serviceBusProcessor.ProcessErrorAsync += ProcessErrorAsync;

        await _serviceBusProcessor.StartProcessingAsync(stoppingToken);

        Console.WriteLine("Billing Consumer Started");
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        try
        {
            var body = args.Message.Body.ToString();

            var order = JsonSerializer.Deserialize<OrderCreatedEvent>(body);

            if (order is null)
            {
                throw new Exception("Invalid Message");
            }

            using var scope = _scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<IBillingMessageProcessor>();
            await processor.ProcessAsync(order);

            await args.CompleteMessageAsync(args.Message);
        }
        catch
        {
            await args.AbandonMessageAsync(args.Message);

            throw;
        }
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        Console.WriteLine(args.Exception);

        return Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_serviceBusProcessor != null)
        {
            await _serviceBusProcessor.StopProcessingAsync(cancellationToken);

            await _serviceBusProcessor.DisposeAsync();
        }

        await base.StopAsync(cancellationToken);
    }
}
