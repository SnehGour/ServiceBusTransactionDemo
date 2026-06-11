using Azure.Messaging.ServiceBus;

var builder = Host.CreateApplicationBuilder(args);

// Service Bus Client registration
builder.Services.AddSingleton<ServiceBusClient>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("ServiceBus");

    return new ServiceBusClient(
        connectionString,
        new ServiceBusClientOptions { EnableCrossEntityTransactions = true }
    );
});

builder.Services.AddHostedService<OrderProcessWorker>();
var host = builder.Build();
host.Run();
