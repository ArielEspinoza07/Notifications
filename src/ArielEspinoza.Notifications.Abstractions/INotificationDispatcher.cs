using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

public interface INotificationDispatcher
{
    Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default);
    Task<Result> SendAsync(IEnumerable<INotifiable> recipients, INotification notification, CancellationToken ct = default);
}