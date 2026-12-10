using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public interface INotificationStore
{
    Task<Result> SaveAsync(NotificationRecord record, CancellationToken ct = default);
}