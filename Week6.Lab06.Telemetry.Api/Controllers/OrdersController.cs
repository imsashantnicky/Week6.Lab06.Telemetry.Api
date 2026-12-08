using Microsoft.AspNetCore.Mvc;
using Week6.Lab06.Telemetry.Api.Models;
using Week6.Lab06.Telemetry.Api.Services;
namespace Week6.Lab06.Telemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(
OrderService service,
ILogger<OrdersController> logger) : ControllerBase
{
    [HttpPost]
    public IActionResult Create([FromBody] CreateOrderRequest request)
    {
        logger.LogInformation("Create order request received.");
        try
        {
            var id = service.CreateOrder(request);
            return Created($"/api/orders/{id}", new { OrderId = id, Status = "Created" });
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Order request validation failed.");
            return BadRequest(new { Error = ex.Message });
        }
    }
    [HttpGet("health-demo")]
    public IActionResult HealthDemo()
    {
        logger.LogDebug("Diagnostic event: health demo called.");
        logger.LogInformation("Health demo endpoint called.");
        return Ok(new { Status = "Healthy" });
    }
    [HttpGet("failure-demo")]
    public IActionResult FailureDemo()
    {
        try
        {
            throw new InvalidOperationException("Demonstration exception.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Demonstration failure captured.");
            return Problem("A demonstration error was logged.");
        }
    }
}