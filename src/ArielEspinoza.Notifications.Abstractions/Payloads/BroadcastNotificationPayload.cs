namespace ArielEspinoza.Notifications.Abstractions.Payloads;

/// <summary>The message pushed to clients by a broadcast notification, serialized as is.</summary>
/// <param name="Title">The title.</param>
/// <param name="Body">The body; optional.</param>
public sealed record BroadcastNotificationPayload(string Title, string? Body = null) : IBroadcastNotificationPayload
{
    /// <summary>When the notification occurred; the creation time unless set.</summary>
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}