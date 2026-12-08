namespace Week6.Lab06.Telemetry.Api.Models;

public sealed record CreateOrderRequest(
string ProductCode,
int Quantity,
decimal UnitPrice);