namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public sealed record DatabaseNotificationPayload(
    string Kind,
    object? Data = null,
    DateTimeOffset? OccurredAt = null) : IDatabaseNotificationPayload
{
    DateTimeOffset IDatabaseNotificationPayload.OccurredAt => OccurredAt ?? DateTimeOffset.UtcNow;
}