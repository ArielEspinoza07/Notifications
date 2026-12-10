namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>A stored notification, mapped by <see cref="NotificationRecordConfiguration"/>.</summary>
public class NotificationRecord
{
    /// <summary>The identifier; a version 7 GUID, sortable by creation time.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>The <c>INotifiable.Id.Value</c> of the recipient; at most 128 characters.</summary>
    public string RecipientId { get; set; } = string.Empty;

    /// <summary>The notification type, such as <c>OrderShipped</c>.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>The payload data serialized as JSON, or <see langword="null"/> when there is none.</summary>
    public string? DataJson { get; set; }

    /// <summary>When the notification occurred.</summary>
    public DateTimeOffset OccurredAt { get; set; }

    /// <summary>When the recipient read it, or <see langword="null"/> while unread.</summary>
    public DateTimeOffset? ReadAt { get; set; }

    /// <summary>Whether the recipient read it.</summary>
    public bool IsRead => ReadAt.HasValue;

    /// <summary>Marks the notification as read. A notification already read keeps its original time.</summary>
    /// <param name="readAt">When it was read; now when <see langword="null"/>.</param>
    public void MarkAsRead(DateTimeOffset? readAt = null)
    {
        ReadAt ??= readAt ?? DateTimeOffset.UtcNow;
    }
}