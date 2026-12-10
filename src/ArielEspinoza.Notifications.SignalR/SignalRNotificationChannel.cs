using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.SignalR;

public sealed class SignalRNotificationChannel(ISignalRBroadcaster broadcaster)
    : INotificationChannel<IBroadcastNotification>
{
    public string Name => "SignalR";

    public async Task<Result> SendAsync(
        INotifiable recipient,
        IBroadcastNotification notification,
        CancellationToken ct = default)
    {
        var targets = notification.BroadcastOn(recipient) as IReadOnlyCollection<BroadcastTarget>
            ?? [.. notification.BroadcastOn(recipient)];

        if (targets.Count == 0)
            return Result.Success();

        var payload = notification.ToBroadcast(recipient);

        return await broadcaster.BroadcastAsync(targets, payload, ct);
    }
}