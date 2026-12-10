namespace ArielEspinoza.Notifications.Abstractions.Payloads;

/// <summary>The data stored for a database notification.</summary>
/// <param name="Kind">The notification type, such as <c>OrderShipped</c>; required.</param>
/// <param name="Data">Extra data, serialized as JSON; optional.</param>
public sealed record DatabaseNotificationPayload(string Kind, object? Data = null) : IDatabaseNotificationPayload
{
    /// <summary>When the notification occurred; the creation time unless set.</summary>
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}