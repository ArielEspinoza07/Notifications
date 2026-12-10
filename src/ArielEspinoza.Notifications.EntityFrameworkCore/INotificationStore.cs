using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public interface INotificationStore
{
    Task<Result> SaveASync(NotificationRecord record, CancellationToken ct = default);
}