using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>Persists notification records. The default implementation uses the registered <c>DbContext</c>.</summary>
public interface INotificationStore
{
    /// <summary>Saves a record.</summary>
    /// <param name="record">The record.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success, or a <c>Notifications.Database.PersistenceFailed</c> failure.</returns>
    Task<Result> SaveAsync(NotificationRecord record, CancellationToken ct = default);
}