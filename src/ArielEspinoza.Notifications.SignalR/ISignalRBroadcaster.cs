using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.SignalR;

public interface ISignalRBroadcaster
{
    Task<Result> BroadcastAsync(
        IEnumerable<BroadcastTarget> targets,
        IBroadcastNotificationPayload payload,
        CancellationToken ct = default);
}