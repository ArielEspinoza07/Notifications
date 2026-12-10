using ArielEspinoza.Notifications.Abstractions.Payloads;

namespace ArielEspinoza.Notifications.Abstractions;

public interface IBroadcastNotification : INotification
{
    IEnumerable<BroadcastTarget> BroadcastOn(INotifiable recipient);
    IBroadcastNotificationPayload ToBroadcast(INotifiable recipient);
}