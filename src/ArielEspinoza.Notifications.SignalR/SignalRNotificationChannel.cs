using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.SignalR;

/// <summary>
/// Pushes <see cref="IBroadcastNotification"/> notifications to SignalR clients. Registered by
/// <see cref="NotificationBuilderExtensions.AddSignalR{THub}"/>.
/// </summary>
/// <param name="broadcaster">Pushes the messages.</param>
public sealed class SignalRNotificationChannel(ISignalRBroadcaster broadcaster)
    : INotificationChannel<IBroadcastNotification>
{
    /// <inheritdoc/>
    public string Name => "SignalR";

    /// <summary>
    /// Pushes the notification to its targets; without targets, or for an <see cref="IOnDemandNotifiable"/> recipient,
    /// nothing is sent.
    /// </summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success, the error of <see cref="IBroadcastNotification.ToBroadcast"/>, or the broadcaster failure.</returns>
    public async Task<Result> SendAsync(
        INotifiable recipient,
        IBroadcastNotification notification,
        CancellationToken ct = default)
    {
        // An on-demand recipient is an address, not a user: there is no one to broadcast to.
        if (recipient is IOnDemandNotifiable)
            return Result.Success();

        IReadOnlyCollection<BroadcastTarget> targets = [.. notification.BroadcastOn(recipient)];

        if (targets.Count == 0)
            return Result.Success();

        var payloadResult = notification.ToBroadcast(recipient);
        if (payloadResult.IsFailure)
            return payloadResult.Error;

        return await broadcaster.BroadcastAsync(targets, payloadResult.Value, ct);
    }
}