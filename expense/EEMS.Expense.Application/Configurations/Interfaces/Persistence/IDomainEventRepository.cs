namespace EEMS.Expense.Application.Interfaces;

public interface IDomainEventRepository : IRepository<DomainEvent>
{
    Task<List<DomainEvent>> GetPendingEventsChunk(int count);
}