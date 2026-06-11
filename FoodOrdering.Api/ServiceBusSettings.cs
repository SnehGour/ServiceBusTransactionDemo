public sealed class ServiceBusSettings
{
    public const string SectionName = "ServiceBus";

    public string ConnectionString { get; init; } = string.Empty;
    public string OrdersQueue { get; init; } = string.Empty;
    public string PaymentsQueue { get; init; } = string.Empty;
}