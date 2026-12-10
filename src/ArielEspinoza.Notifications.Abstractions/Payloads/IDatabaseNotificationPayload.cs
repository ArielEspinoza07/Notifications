namespace ArielEspinoza.Notifications.Abstractions.Payloads;

/// <summary>The data stored for a database notification.</summary>
public interface IDatabaseNotificationPayload
{
    /// <summary>The notification type, such as <c>OrderShipped</c>; required.</summary>
    string Kind { get; }

    /// <summary>Extra data, serialized as JSON; optional.</summary>
    object? Data { get; }

    /// <summary>When the notification occurred.</summary>
    DateTimeOffset OccurredAt { get; }
}