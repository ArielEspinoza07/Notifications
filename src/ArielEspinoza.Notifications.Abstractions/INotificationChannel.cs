using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

public interface INotificationChannel
{
    string Name { get; }

    Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default);
}

public interface INotificationChannel<in TNotification> : INotificationChannel
    where TNotification : INotification
{
    Task<Result> SendAsync(INotifiable recipient, TNotification notification, CancellationToken ct = default);

    Task<Result> INotificationChannel.SendAsync(
        INotifiable recipient,
        INotification notification,
        CancellationToken ct)
        => notification is TNotification typedNotification
            ? SendAsync(recipient, typedNotification, ct)
            : Task.FromResult(Result.Success());
}

public interface INotificationChannel<in TNotification, in TRecipient> : INotificationChannel<TNotification>
    where TNotification : INotification
    where TRecipient : INotifiable
{
    Task<Result> SendAsync(TRecipient recipient, TNotification notification, CancellationToken ct = default);

    Task<Result> INotificationChannel.SendAsync(
        INotifiable recipient,
        INotification notification,
        CancellationToken ct)
        => notification is TNotification typedNotification && recipient is TRecipient typedRecipient
            ? SendAsync(typedRecipient, typedNotification, ct)
            : Task.FromResult(Result.Success());
}