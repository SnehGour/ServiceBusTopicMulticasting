using Azure.Messaging.ServiceBus;
using FoodDeliveryWithAzure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"]!;

    return new ServiceBusClient(connectionString);
});

builder.Services.AddScoped<IDeliveryMessageProcessor, DeliveryMessageProcessor>();

builder.Services.AddHostedService<DeliveryBackgroundService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => "Delivery API Running");

app.Run();
