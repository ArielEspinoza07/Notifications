using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

// Reads without tracking and updates with ExecuteUpdate, so the application's DbContext is left as it was.
internal sealed partial class EfCoreNotificationInbox<TDbContext> : INotificationInbox
    where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger _logger;

    public EfCoreNotificationInbox(
        TDbContext dbContext,
        ILogger<EfCoreNotificationInbox<TDbContext>>? logger = null,
        TimeProvider? timeProvider = null)
    {
        _dbContext = dbContext;
        _logger = logger ?? NullLogger<EfCoreNotificationInbox<TDbContext>>.Instance;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    private IQueryable<NotificationRecord> Notifications => _dbContext.Set<NotificationRecord>();

    public Task<Result<IReadOnlyList<StoredNotification>>> GetAsync(
        INotifiableIdentifier recipientId,
        bool unreadOnly = false,
        int take = 50,
        CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);

        return ExecuteAsync(nameof(GetAsync), recipientValue, async () =>
        {
            var query = Notifications.AsNoTracking().Where(r => r.RecipientId == recipientValue);
            if (unreadOnly)
                query = query.Where(r => r.ReadAt == null);

            IReadOnlyList<StoredNotification> notifications = await query
                .OrderByDescending(r => r.OccurredAt)
                .ThenByDescending(r => r.Id)
                .Take(take)
                .Select(r => new StoredNotification(r.Id, r.Kind, r.DataJson, r.OccurredAt, r.ReadAt))
                .ToListAsync(ct);

            return notifications;
        }, ct);
    }

    public Task<Result<int>> CountUnreadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);

        return ExecuteAsync(nameof(CountUnreadAsync), recipientValue,
            () => Notifications.CountAsync(r => r.RecipientId == recipientValue && r.ReadAt == null, ct), ct);
    }

    public async Task<Result> MarkAsReadAsync(INotifiableIdentifier recipientId, Guid notificationId, CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);
        var now = _timeProvider.GetUtcNow();

        var found = await ExecuteAsync(nameof(MarkAsReadAsync), recipientValue, async () =>
        {
            var marked = await Notifications
                .Where(r => r.Id == notificationId && r.RecipientId == recipientValue && r.ReadAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReadAt, now), ct);

            // Nothing marked: already read, or not a notification of this recipient.
            return marked > 0
                || await Notifications.AnyAsync(r => r.Id == notificationId && r.RecipientId == recipientValue, ct);
        }, ct);

        if (found.IsFailure)
            return found.Error;

        if (!found.Value)
        {
            return Error.NotFound(
                "Notifications.Database.NotFound",
                $"Notification '{notificationId}' was not found for recipient '{recipientValue}'.");
        }

        return Result.Success();
    }

    public Task<Result<int>> MarkAllAsReadAsync(INotifiableIdentifier recipientId, CancellationToken ct = default)
    {
        var recipientValue = GetValue(recipientId);
        var now = _timeProvider.GetUtcNow();

        return ExecuteAsync(nameof(MarkAllAsReadAsync), recipientValue, () => Notifications
            .Where(r => r.RecipientId == recipientValue && r.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.ReadAt, now), ct), ct);
    }

    // Database errors become a logged failure, as in EfCoreNotificationStore; cancellation propagates.
    private async Task<Result<T>> ExecuteAsync<T>(
        string operation,
        string recipientValue,
        Func<Task<T>> action,
        CancellationToken ct)
    {
        try
        {
            return await action();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            LogOperationFailed(ex, operation, recipientValue);
            return Error.Failure(
                "Notifications.Database.InboxFailed",
                $"Failed to access the notifications of recipient '{recipientValue}'.");
        }
    }

    private static string GetValue(INotifiableIdentifier recipientId)
    {
        ArgumentNullException.ThrowIfNull(recipientId);
        if (string.IsNullOrWhiteSpace(recipientId.Value))
            throw new ArgumentException("The recipient identifier has an empty value.", nameof(recipientId));

        return recipientId.Value;
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "Notification inbox operation {Operation} failed for recipient '{RecipientId}'.")]
    private partial void LogOperationFailed(Exception exception, string operation, string recipientId);
}