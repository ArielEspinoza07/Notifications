using ArielEspinoza.Notifications.Abstractions.Payloads;

namespace ArielEspinoza.Notifications.Abstractions;

public interface IDatabaseNotification : INotification
{
    IDatabaseNotificationPayload ToDatabase(INotifiable recipient);
}