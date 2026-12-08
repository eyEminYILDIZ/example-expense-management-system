namespace EEMS.Notification.Application.Interfaces;

public interface INotificationRootRepository
{
    // the current user's notifications, newest first
    Task<(List<NotificationRoot> Items, int TotalCount)> GetAll(int skip, int take, CancellationToken cancellationToken);
    void Create(NotificationRoot notificationRoot);
    void Update(NotificationRoot notificationRoot);
}
