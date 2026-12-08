using EEMS.Notification.Domain.Base;

namespace EEMS.Notification.Application.Interfaces;

public interface IRepository<T> where T : class, ICoreEntity
{
    void Create(T entity);
    void Update(T entity);
    // soft delete for ITrackableEntity, otherwise the row is removed
    void Delete(T entity);
    Task<T> GetById(Guid id, CancellationToken cancellationToken = default);
    Task<List<T>> GetAll(CancellationToken cancellationToken = default);
    Task<(List<T> Items, int TotalCount)> GetAll(int skip, int take, CancellationToken cancellationToken);
}
