using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.EntityFrameworkCore;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

// Reads without tracking and updates with ExecuteUpdate, so the application's DbContext is left as it was.
internal sealed class EfCoreNotificationInbox<TDbContext>(TDbContext dbContext, TimeProvider? timeProvider = null)
    : INotificationInbox
    where TDbContext : DbContext
{
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    private IQueryable<NotificationRecord> Notifications => dbContext.Set<NotificationRecord>();

    public async Task<IReadOnlyList<StoredNotification>> GetAsync(
        INotifiableIdentifier recipientId,
        bool unreadOnly = false,
        int take = 50,
        CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);

        var query = Notifications.AsNoTracking().Where(r => r.RecipientId == recipientValue);
        if (unreadOnly)
            query = query.Where(r => r.ReadAt == null);

        return await query
            .OrderByDescending(r => r.OccurredAt)
            .ThenByDescending(r => r.Id)
            .Take(take)
            .Select(r => new StoredNotification(r.Id, r.Kind, r.DataJson, r.OccurredAt, r.ReadAt))
            .ToListAsync(ct);
    }

    public Task<int> CountUnreadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);

        return Notifications.CountAsync(r => r.RecipientId == recipientValue && r.ReadAt == null, ct);
    }

    public async Task<Result> MarkAsReadAsync(INotifiableIdentifier recipientId, Guid notificationId, CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);
        var now = _timeProvider.GetUtcNow();

        var marked = await Notifications
            .Where(r => r.Id == notificationId && r.RecipientId == recipientValue && r.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReadAt, now), ct);

        // Nothing marked: already read, or not a notification of this recipient.
        if (marked == 0 && !await Notifications.AnyAsync(r => r.Id == notificationId && r.RecipientId == recipientValue, ct))
        {
            return Error.NotFound(
                "Notifications.Database.NotFound",
                $"Notification '{notificationId}' was not found for recipient '{recipientValue}'.");
        }

        return Result.Success();
    }

    public Task<int> MarkAllAsReadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);
        var now = _timeProvider.GetUtcNow();

        return Notifications
            .Where(r => r.RecipientId == recipientValue && r.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReadAt, now), ct);
    }

    private static string GetValue(INotifiableIdentifier recipientId)
    {
        ArgumentNullException.ThrowIfNull(recipientId);
        if (string.IsNullOrWhiteSpace(recipientId.Value))
            throw new ArgumentException("The recipient identifier has an empty value.", nameof(recipientId));

        return recipientId.Value;
    }
}