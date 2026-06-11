using System.Transactions;
using Azure.Messaging.ServiceBus;

public class OrderProcessWorker(ServiceBusClient client, IConfiguration config) : BackgroundService
{
    private readonly ServiceBusClient _client = client;
    private readonly IConfiguration _config = config;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processor = _client.CreateProcessor(
            "orders",
            new ServiceBusProcessorOptions { AutoCompleteMessages = false }
        );

        processor.ProcessMessageAsync += ProcessMessageAsync;
        processor.ProcessErrorAsync += ProcessErrorAsync;

        await processor.StartProcessingAsync(stoppingToken);

        Console.WriteLine("Order Processor Started");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        Console.WriteLine($"Message Received: {args.Message.Body}");
        var paymentQueue = _config.GetConnectionString("PaymentsQueue");

        ServiceBusSender paymentSender = _client.CreateSender(paymentQueue);

        var message = new ServiceBusMessage(args.Message.Body);

        using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

        await paymentSender.SendMessageAsync(message);
        throw new Exception("Boom!");
        await args.CompleteMessageAsync(args.Message);

        scope.Complete();
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs errorArgs)
    {
        Console.WriteLine(errorArgs.Exception);
        return Task.CompletedTask;
    }
}
