using Azure.Messaging.ServiceBus.Administration;
using Microsoft.Extensions.Configuration;

IConfiguration configuration =
    new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

string connectionString =
    configuration["ServiceBus:ConnectionString"]!;

var adminClient =
    new ServiceBusAdministrationClient(connectionString);

const string topicName = "orders-topic";

if (!await adminClient.TopicExistsAsync(topicName))
{
    var topicOptions = new CreateTopicOptions(topicName)
    {
        RequiresDuplicateDetection = true,

        DuplicateDetectionHistoryTimeWindow =
            TimeSpan.FromMinutes(10)
    };

    await adminClient.CreateTopicAsync(topicOptions);

    Console.WriteLine($"Topic Created: {topicName}");
}
else
{
    Console.WriteLine($"Topic Exists: {topicName}");
}

string[] subscriptions =
{
    "billing-subscription",
    "delivery-subscription",
    "analytics-subscription"
};

foreach (string subscription in subscriptions)
{
    if (!await adminClient.SubscriptionExistsAsync(
            topicName,
            subscription))
    {
        var options =
            new CreateSubscriptionOptions(
                topicName,
                subscription)
            {
                MaxDeliveryCount = 5
            };

        await adminClient.CreateSubscriptionAsync(
            options);

        Console.WriteLine(
            $"Subscription Created: {subscription}");
    }
}