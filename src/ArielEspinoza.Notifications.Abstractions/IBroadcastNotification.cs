using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A notification pushed in real time to connected clients, e.g. through SignalR.</summary>
public interface IBroadcastNotification : INotification
{
    /// <summary>The targets that receive the notification for a recipient.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The targets; none skips the broadcast.</returns>
    IEnumerable<BroadcastTarget> BroadcastOn(INotifiable recipient);

    /// <summary>Builds the message pushed to the clients.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The message, or the error that prevents building it.</returns>
    Result<IBroadcastNotificationPayload> ToBroadcast(INotifiable recipient);
}