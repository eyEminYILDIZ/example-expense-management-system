namespace EEMS.Expense.Application.Interfaces;

public interface IMessageBus
{
    // Returns only after the broker has accepted the message, throws otherwise.
    Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken);
}
