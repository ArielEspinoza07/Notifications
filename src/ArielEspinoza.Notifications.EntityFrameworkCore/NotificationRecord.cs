namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public class NotificationRecord
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid RecipientId { get; set; }
    public string Kind { get; set; } = string.Empty;
    public string? DataJson { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ReadAt { get; set; }

    public bool IsRead => ReadAt.HasValue;

    public void MarkAsRead(DateTimeOffset? readAt = null)
    {
        ReadAt ??= readAt ?? DateTimeOffset.UtcNow;
    }
}