using Analytics.Customer.Services;
using Azure.Messaging.ServiceBus;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton(sp =>
{
    string connectionString = builder.Configuration["ServiceBus:ConnectionString"]!;

    return new ServiceBusClient(connectionString);
});

builder.Services.AddScoped<IAnalyticsMessageProcessor, AnalyticsMessageProcessor>();

builder.Services.AddHostedService<AnalyticsBackgroundService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet(
    "/",
    () =>
    {
        return "Analytics API Running";
    }
);

app.MapGet(
    "/health",
    () =>
    {
        return Results.Ok(
            new
            {
                Service = "Analytics",
                Status = "Healthy",
                Time = DateTime.UtcNow,
            }
        );
    }
);

app.Run();
