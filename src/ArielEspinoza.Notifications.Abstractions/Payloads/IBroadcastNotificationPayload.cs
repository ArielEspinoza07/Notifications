namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public interface IBroadcastNotificationPayload
{
    string Title { get; }
    string? Body { get; }
    DateTimeOffset OccurredAt { get; }
}