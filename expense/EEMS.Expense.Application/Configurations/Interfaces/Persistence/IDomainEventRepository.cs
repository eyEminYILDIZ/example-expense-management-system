namespace EEMS.Expense.Application.Interfaces;

public interface IDomainEventRepository
{
    void Create(DomainEvent domainEvent);
    Task<DomainEvent> GetById(Guid id);
    void Update(DomainEvent domainEvent);
    void Delete(DomainEvent domainEvent);
    Task<List<DomainEvent>> GetAll();
    Task<List<DomainEvent>> GetPendingEventsChunk(int count);
}