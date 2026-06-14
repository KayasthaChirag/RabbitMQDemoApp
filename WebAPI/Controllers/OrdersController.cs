using MassTransit;
using Microsoft.AspNetCore.Mvc;
using RabbiMQ.Core;
using static RabbiMQ.Core.SharedContracts;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;

    public OrdersController(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    public async Task<IActionResult> SendOrder([FromBody] SendOrderRequest request)
    {
        var orderMessage = new SubmitOrder(
            OrderId: Guid.NewGuid(),
            CustomerName: request.CustomerName,
            Amount: request.Amount,
            Timestamp: DateTime.UtcNow
        );

        try
        {
            // 2. Publish the message to the RabbitMQ Exchange
            await _publishEndpoint.Publish(orderMessage);

            // 3. Return a 202 Accepted response to the client
            return Accepted(new
            {
                Success = true,
                Message = "Order received and queued for processing.",
                OrderId = orderMessage.OrderId
            });
        }
        catch (Exception ex)
        {
            // Return a 500 Internal Server Error if the broker is down
            return StatusCode(500, new { Success = false, Message = "An error occurred while queuing the order." });
        }
    }
}
