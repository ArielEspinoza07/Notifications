using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.MailKit;

public interface IMailKitSender
{
    Task<Result> SendAsync(IMailNotificationPayload payload, CancellationToken ct = default);
}