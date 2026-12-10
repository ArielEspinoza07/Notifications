namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public sealed record BroadcastNotificationPayload(
    string Title,
    string? Body = null,
    DateTimeOffset? OccurredAt = null) : IBroadcastNotificationPayload
{
    DateTimeOffset IBroadcastNotificationPayload.OccurredAt => OccurredAt ?? DateTimeOffset.UtcNow;
}