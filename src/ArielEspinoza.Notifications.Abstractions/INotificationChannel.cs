using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>
/// Delivers notifications through one medium, such as email, a database or SignalR. Prefer implementing
/// <see cref="INotificationChannel{TNotification}"/> or <see cref="INotificationChannel{TNotification, TRecipient}"/>,
/// which skip notifications and recipients the channel does not handle.
/// </summary>
public interface INotificationChannel
{
    /// <summary>The channel name, used in error codes such as <c>Notifications.{Name}.UnhandledException</c>.</summary>
    string Name { get; }

    /// <summary>Sends a notification to a recipient, or skips it if the channel does not handle it.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success when sent or skipped; the failure otherwise.</returns>
    Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default);
}

/// <summary>A channel for notifications of type <typeparamref name="TNotification"/>; others are skipped.</summary>
/// <typeparam name="TNotification">The notifications the channel handles.</typeparam>
public interface INotificationChannel<in TNotification> : INotificationChannel
    where TNotification : INotification
{
    /// <summary>Sends a notification the channel handles.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success, or the failure.</returns>
    Task<Result> SendAsync(INotifiable recipient, TNotification notification, CancellationToken ct = default);

    Task<Result> INotificationChannel.SendAsync(
        INotifiable recipient,
        INotification notification,
        CancellationToken ct)
        => notification is TNotification typedNotification
            ? SendAsync(recipient, typedNotification, ct)
            : Task.FromResult(Result.Success());
}

/// <summary>
/// A channel for notifications of type <typeparamref name="TNotification"/> sent to recipients of type
/// <typeparamref name="TRecipient"/>, such as email to <see cref="IMailNotifiable"/>; any other combination is skipped.
/// </summary>
/// <typeparam name="TNotification">The notifications the channel handles.</typeparam>
/// <typeparam name="TRecipient">The recipients the channel can reach.</typeparam>
public interface INotificationChannel<in TNotification, in TRecipient> : INotificationChannel
    where TNotification : INotification
    where TRecipient : INotifiable
{
    /// <summary>Sends a notification the channel handles to a recipient it can reach.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success, or the failure.</returns>
    Task<Result> SendAsync(TRecipient recipient, TNotification notification, CancellationToken ct = default);

    Task<Result> INotificationChannel.SendAsync(
        INotifiable recipient,
        INotification notification,
        CancellationToken ct)
        => notification is TNotification typedNotification && recipient is TRecipient typedRecipient
            ? SendAsync(typedRecipient, typedNotification, ct)
            : Task.FromResult(Result.Success());
}