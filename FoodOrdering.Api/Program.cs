using Azure.Core;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// --- 1. OpenAPI Configuration (.NET 9 Native) ---
builder.Services.AddOpenApi();

// --- 2. Application Services ---
// config registration
builder.Services.Configure<ServiceBusSettings>(
    builder.Configuration.GetSection(ServiceBusSettings.SectionName)
);

// Service bus client Registration
builder.Services.AddSingleton(sp =>
{
    var settings = sp.GetRequiredService<IOptions<ServiceBusSettings>>().Value;
    return new ServiceBusClient(settings.ConnectionString);
});

// Registering OrderPublisher
builder.Services.AddSingleton<OrderPublisher>();

var app = builder.Build();

// --- 3. HTTP Request Pipeline ---
if (app.Environment.IsDevelopment())
{
    // Generate the underlying OpenAPI JSON document (/openapi/v1.json)
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// --- 4. API Endpoints ---
app.MapGet("/", () => Results.Ok("orders api is live!!!"));

app.MapPost(
        "/orders",
        async (CreateOrderRequest request, OrderPublisher orderPublisher) =>
        {
            var order = new OrderCreatedEvent(request.OrderId, request.Amount);
            await orderPublisher.PublishAsync(order);
            return Results.Ok(order);
        }
    )
    .WithOpenApi();

app.Run();
