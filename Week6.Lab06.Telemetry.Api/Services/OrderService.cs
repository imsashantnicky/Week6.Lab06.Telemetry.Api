using Serilog.Context;
using Week6.Lab06.Telemetry.Api.Models;
namespace Week6.Lab06.Telemetry.Api.Services;

public sealed class OrderService(ILogger<OrderService> logger)
{
    public Guid CreateOrder(CreateOrderRequest request)
    {
        using (LogContext.PushProperty("ProductCode", request.ProductCode))
        using (LogContext.PushProperty("Quantity", request.Quantity))
        {
            if (string.IsNullOrWhiteSpace(request.ProductCode))
            {
                logger.LogWarning("Order rejected: product code is missing.");
                throw new ArgumentException("Product code is required.");
            }
            if (request.Quantity <= 0 || request.Quantity > 100)
            {
                logger.LogWarning(
                "Order rejected: invalid quantity {Quantity}.",
                request.Quantity);
                throw new ArgumentOutOfRangeException(
                nameof(request.Quantity), "Quantity must be between 1 and 100.");
            }
            if (request.UnitPrice <= 0 || request.UnitPrice > 100000)
            {
                logger.LogWarning("Order rejected: invalid unit price.");
                throw new ArgumentOutOfRangeException(
                nameof(request.UnitPrice), "Unit price is outside the allowed range.");
            }
            var id = Guid.NewGuid();
            var total = request.Quantity * request.UnitPrice;
            logger.LogInformation(
            "Order created. OrderId: {OrderId}, Quantity: {Quantity}, Total: {Total}",
            id, request.Quantity, total);
            return id;
        }
    }
}