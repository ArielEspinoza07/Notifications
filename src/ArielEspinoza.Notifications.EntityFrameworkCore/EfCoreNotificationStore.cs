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

    public async Task<Result> SaveASync(NotificationRecord record, CancellationToken ct = default)
    {
        try
        {
            dbContext.Set<NotificationRecord>().Add(record);

            if (_options.AutoSaveChanges)
                await dbContext.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Error.Failure(
                "Notifications.Database.PersistenceFailed",
                $"Failed to persist notification for recipient '{record.RecipientId}': '{ex.Message}.");
        }
    }
}