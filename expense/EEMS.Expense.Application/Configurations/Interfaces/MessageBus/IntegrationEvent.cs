namespace EEMS.Expense.Application.Interfaces;

// Message contract shared with consumers, sent as JSON.
public record IntegrationEvent(
    Guid EventId,
    string EventName,
    Guid ExpenseId,
    Guid ApprovalId,
    string UserMessage,
    Guid? TriggeredById,
    DateTime OccurredAt);
