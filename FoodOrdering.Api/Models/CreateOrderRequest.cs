// Using a 'record' is the modern, clean way to handle DTOs (Data Transfer Objects) in .NET
public record CreateOrderRequest(string OrderId, int Amount);
