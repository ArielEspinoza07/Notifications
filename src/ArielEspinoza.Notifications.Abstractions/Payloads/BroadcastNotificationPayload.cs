namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public sealed record BroadcastNotificationPayload(string Title, string? Body = null) : IBroadcastNotificationPayload
{
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}