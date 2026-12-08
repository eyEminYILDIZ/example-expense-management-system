namespace EEMS.Expense.Infrastructure.Persistence;

using EEMS.Expense.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

public class DomainEventRepository : Repository<DomainEvent>, IDomainEventRepository
{
    public DomainEventRepository(ExpenseDbContext context) : base(context)
    {
    }

    public Task<List<DomainEvent>> GetPendingEventsChunk(int count)
    {
        return Set.Where(de => !de.IsPublished && !de.IsDeleted)
                  .OrderBy(de => de.CreatedAt)
                  .Take(count)
                  .ToListAsync();
    }
}
