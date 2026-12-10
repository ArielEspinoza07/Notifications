namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public interface IDatabaseNotificationPayload
{
    string Kind { get; }
    object? Data { get; }
    DateTimeOffset OccurredAt { get; }
}