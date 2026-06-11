using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Options;

public class OrderPublisher(ServiceBusClient client, IOptions<ServiceBusSettings> settings)
{
    private readonly ServiceBusClient _client = client;
    private readonly IOptions<ServiceBusSettings> _settings = settings;

    public async Task PublishAsync(OrderCreatedEvent order)
    {
        ServiceBusSender sender = _client.CreateSender(_settings.Value.OrdersQueue);
        string payload = JsonSerializer.Serialize(order);

        var message = new ServiceBusMessage(payload);

        await sender.SendMessageAsync(message);
    }
}
