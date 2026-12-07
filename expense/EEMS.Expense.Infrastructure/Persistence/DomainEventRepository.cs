namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class DomainEventRepository : IDomainEventRepository
{
    private readonly ExpenseDbContext _context;
    private readonly IAuthService _authService;

    public DomainEventRepository(ExpenseDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public void Create(DomainEvent domainEvent)
    {
        _context.DomainEvents.Add(domainEvent);
    }

    // soft delete
    public void Delete(DomainEvent domainEvent)
    {
        domainEvent.IsDeleted = true;
        _context.DomainEvents.Update(domainEvent);
    }

    public Task<List<DomainEvent>> GetAll()
    {
        return _context.DomainEvents
                        .ToListAsync();
    }

    public Task<List<DomainEvent>> GetPendingEventsChunk(int count)
    {
        return _context.DomainEvents
                        .Where(de => !de.IsPublished && !de.IsDeleted)
                        .OrderBy(de => de.CreatedAt)
                        .Take(count)
                        .ToListAsync();
    }

    public async Task<DomainEvent> GetById(Guid id)
    {
        return await _context.DomainEvents
                                .Where(de => de.Id == id)
                                .FirstOrDefaultAsync();
    }

    public void Update(DomainEvent domainEvent)
    {
        _context.DomainEvents.Update(domainEvent);
    }
}