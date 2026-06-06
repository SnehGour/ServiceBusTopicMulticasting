using Azure.Messaging.ServiceBus;
using Billing.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"]!;

    return new ServiceBusClient(connectionString);
});

builder.Services.AddSingleton<IBillingMessageProcessor, BillingMessageProcessor>();

builder.Services.AddHostedService<BillingBackgroundService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => "Billing API Running");

app.Run();
