using ArielEspinoza.Results;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

internal sealed class EfCoreNotificationStore<TDbContext>(
    TDbContext dbContext,
    IOptions<EfCoreNotificationOptions> options) : INotificationStore
    where TDbContext : DbContext
{
    private readonly EfCoreNotificationOptions _options = options.Value;

    public async Task<Result> SaveAsync(NotificationRecord record, CancellationToken ct = default)
    {
        var entry = dbContext.Set<NotificationRecord>().Add(record);

        try
        {
            if (_options.AutoSaveChanges)
                await dbContext.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (Exception ex)
        {
            // The context is the application's: a record left tracked would be inserted again by its next SaveChanges.
            entry.State = EntityState.Detached;

            if (ex is OperationCanceledException && ct.IsCancellationRequested)
                throw;

            return Error.Failure(
                "Notifications.Database.PersistenceFailed",
                $"Failed to persist notification for recipient '{record.RecipientId}': {ex.Message}");
        }
    }
}