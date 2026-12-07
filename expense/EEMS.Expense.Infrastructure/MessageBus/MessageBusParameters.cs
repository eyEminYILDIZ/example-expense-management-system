namespace EEMS.Expense.Infrastructure.MessageBus;

public class MessageBusParameters
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";

    public string ExchangeName { get; set; } = "eems.expense.events";

    // Declared by the publisher too, so events are kept even before the consumer has ever started.
    public string NotificationQueueName { get; set; } = "eems.notification.expense-events";
    public string NotificationBindingKey { get; set; } = "expense.*";
}
