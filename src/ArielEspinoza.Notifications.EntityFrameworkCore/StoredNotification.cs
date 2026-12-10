using System.Text.Json;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>A stored notification, as read by <see cref="INotificationInbox"/>.</summary>
/// <param name="Id">The <see cref="NotificationRecord.Id"/>, used to mark it as read.</param>
/// <param name="Kind">The notification type, such as <c>OrderShipped</c>.</param>
/// <param name="DataJson">The payload data serialized as JSON, or <see langword="null"/> when there is none.</param>
/// <param name="OccurredAt">When the notification occurred.</param>
/// <param name="ReadAt">When the recipient read it, or <see langword="null"/> while unread.</param>
public sealed record StoredNotification(
    Guid Id,
    string Kind,
    string? DataJson,
    DateTimeOffset OccurredAt,
    DateTimeOffset? ReadAt)
{
    private static readonly JsonSerializerOptions DefaultSerializerOptions = new(JsonSerializerDefaults.Web);

    /// <summary>Whether the recipient read it.</summary>
    public bool IsRead => ReadAt.HasValue;

    /// <summary>Deserializes <see cref="DataJson"/>, usually after checking <see cref="Kind"/>.</summary>
    /// <typeparam name="T">The type of the payload data.</typeparam>
    /// <param name="options">
    /// The serializer options; web settings when <see langword="null"/>, the default of
    /// <see cref="EfCoreNotificationOptions.JsonSerializerOptions"/>. Pass the same options if you changed them there.
    /// </param>
    /// <returns>The data, or <see langword="default"/> when there is none.</returns>
    /// <exception cref="JsonException"><see cref="DataJson"/> does not match <typeparamref name="T"/>.</exception>
    public T? GetData<T>(JsonSerializerOptions? options = null) =>
        DataJson is null ? default : JsonSerializer.Deserialize<T>(DataJson, options ?? DefaultSerializerOptions);
}