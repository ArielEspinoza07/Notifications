using ArielEspinoza.Results;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

internal sealed partial class EfCoreNotificationStore<TDbContext> : INotificationStore
    where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;
    private readonly EfCoreNotificationOptions _options;
    private readonly ILogger _logger;

    public EfCoreNotificationStore(
        TDbContext dbContext,
        IOptions<EfCoreNotificationOptions> options,
        ILogger<EfCoreNotificationStore<TDbContext>>? logger = null)
    {
        _dbContext = dbContext;
        _options = options.Value;
        _logger = logger ?? NullLogger<EfCoreNotificationStore<TDbContext>>.Instance;
    }

    public async Task<Result> SaveAsync(NotificationRecord record, CancellationToken ct = default)
    {
        var entry = _dbContext.Set<NotificationRecord>().Add(record);

        try
        {
            if (_options.AutoSaveChanges)
                await _dbContext.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (Exception ex)
        {
            // The context is the application's: a record left tracked would be inserted again by its next SaveChanges.
            entry.State = EntityState.Detached;

            if (ex is OperationCanceledException && ct.IsCancellationRequested)
                throw;

            LogSaveFailed(ex, record.RecipientId);
            return Error.Failure(
                "Notifications.Database.PersistenceFailed",
                $"Failed to persist the notification for recipient '{record.RecipientId}'.");
        }
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "Failed to persist the notification for recipient '{RecipientId}'.")]
    private partial void LogSaveFailed(Exception exception, string recipientId);
}