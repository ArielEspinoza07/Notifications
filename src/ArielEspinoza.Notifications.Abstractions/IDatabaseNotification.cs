using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A notification stored in a database, e.g. for an in-app notification list.</summary>
public interface IDatabaseNotification : INotification
{
    /// <summary>Builds the record stored for a recipient.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The stored data, or the error that prevents building it.</returns>
    Result<IDatabaseNotificationPayload> ToDatabase(INotifiable recipient);
}