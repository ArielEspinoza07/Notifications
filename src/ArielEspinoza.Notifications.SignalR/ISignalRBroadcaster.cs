using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.SignalR;

/// <summary>Pushes broadcast payloads to SignalR clients.</summary>
public interface ISignalRBroadcaster
{
    /// <summary>
    /// Invokes the configured client method (<see cref="SignalRNotificationOptions.ClientMethodName"/>) on every target.
    /// </summary>
    /// <param name="targets">The targets.</param>
    /// <param name="payload">The message, serialized as its runtime type.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success, or a <c>Notifications.SignalR.BroadcastFailed</c> failure.</returns>
    Task<Result> BroadcastAsync(
        IEnumerable<BroadcastTarget> targets,
        IBroadcastNotificationPayload payload,
        CancellationToken ct = default);
}