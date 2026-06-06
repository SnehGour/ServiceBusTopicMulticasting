using Microsoft.AspNetCore.Mvc;
using Order.Api.Models;
using Order.Api.Services;
using Shared.Events;

namespace Order.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IServiceBusPublisher _publisher;

    public OrdersController(IServiceBusPublisher publisher)
    {
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        CreateOrderRequest request)
    {
        var orderEvent = new OrderCreatedEvent
        {
            EventId = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow,
            OrderId = Guid.NewGuid().ToString(),
            CustomerId = request.CustomerId,
            TotalAmount = request.TotalAmount,
            CorrelationId = Guid.NewGuid().ToString()
        };

        await _publisher.PublishAsync(orderEvent);

        return Ok(orderEvent);
    }
}