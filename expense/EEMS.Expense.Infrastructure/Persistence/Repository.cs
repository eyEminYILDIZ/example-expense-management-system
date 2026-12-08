using EEMS.Expense.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace EEMS.Expense.Infrastructure.Persistence;

public class Repository<T> : IRepository<T> where T : class, ICoreEntity
{
    protected readonly ExpenseDbContext Context;

    public Repository(ExpenseDbContext context)
    {
        Context = context;
    }

    protected DbSet<T> Set => Context.Set<T>();

    // base of every generic read, override to restrict which rows are visible
    protected virtual IQueryable<T> Query() => Set;

    // related data loaded by GetById
    protected virtual IQueryable<T> IncludeForDetail(IQueryable<T> query) => query;

    // related data loaded by the paged GetAll
    protected virtual IQueryable<T> IncludeForList(IQueryable<T> query) => query;

    // paging needs a stable order
    protected virtual IOrderedQueryable<T> Order(IQueryable<T> query) => query.OrderBy(e => e.Id);

    public virtual void Create(T entity)
    {
        Set.Add(entity);
    }

    public virtual void Update(T entity)
    {
        // only this row: Set.Update would also mark the loaded related rows as modified
        Context.Entry(entity).State = EntityState.Modified;
    }

    public virtual void Delete(T entity)
    {
        if (entity is ITrackableEntity trackable)
        {
            trackable.IsDeleted = true;
            trackable.DeletedAt = DateTime.UtcNow;
            Update(entity);
        }
        else
        {
            Set.Remove(entity);
        }
    }

    public Task<T> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        return IncludeForDetail(Query()).FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public Task<List<T>> GetAll(CancellationToken cancellationToken = default)
    {
        return Order(Query()).ToListAsync(cancellationToken);
    }

    public Task<(List<T> Items, int TotalCount)> GetAll(int skip, int take, CancellationToken cancellationToken)
    {
        return ToPage(IncludeForList(Query()), skip, take, cancellationToken);
    }

    protected async Task<(List<T> Items, int TotalCount)> ToPage(
        IQueryable<T> query, int skip, int take, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await Order(query).Skip(skip).Take(take).ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}
