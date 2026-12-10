using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

public interface IMailNotification : INotification
{
    Result<IMailNotificationPayload> ToMail(IMailNotifiable recipient);
}