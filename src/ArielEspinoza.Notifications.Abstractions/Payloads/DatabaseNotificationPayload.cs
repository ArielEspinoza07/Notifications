namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public sealed record DatabaseNotificationPayload(string Kind, object? Data = null) : IDatabaseNotificationPayload
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}