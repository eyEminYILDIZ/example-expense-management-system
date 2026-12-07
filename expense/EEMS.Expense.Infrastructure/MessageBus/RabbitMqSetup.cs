using RabbitMQ.Client;

namespace EEMS.Expense.Infrastructure.MessageBus;

// Connection and topology setup shared by the publisher and the consumer.
public static class RabbitMqSetup
{
    public static ConnectionFactory CreateConnectionFactory(MessageBusParameters parameters, string clientName) => new()
    {
        HostName = parameters.HostName,
        Port = parameters.Port,
        UserName = parameters.UserName,
        Password = parameters.Password,
        VirtualHost = parameters.VirtualHost,
        ClientProvidedName = clientName
    };

    // declaring is idempotent, so it does not matter which side starts first
    public static async Task DeclareTopologyAsync(IChannel channel, MessageBusParameters parameters, CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(parameters.ExchangeName, ExchangeType.Topic,
            durable: true, autoDelete: false, cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(parameters.NotificationQueueName,
            durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);

        await channel.QueueBindAsync(parameters.NotificationQueueName, parameters.ExchangeName,
            parameters.NotificationBindingKey, cancellationToken: cancellationToken);
    }
}
