namespace ArielEspinoza.Notifications.Abstractions.Payloads;

/// <summary>The message pushed to clients by a broadcast notification.</summary>
public interface IBroadcastNotificationPayload
{
    /// <summary>The title.</summary>
    string Title { get; }

    /// <summary>The body; optional.</summary>
    string? Body { get; }

    /// <summary>When the notification occurred.</summary>
    DateTimeOffset OccurredAt { get; }
}