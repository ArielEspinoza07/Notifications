using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.MailKit;

public sealed class MailKitNotificationChannel(IMailKitSender sender)
    : INotificationChannel<IMailNotification, IMailNotifiable>
{
    public string Name => "MailKit";

    public async Task<Result> SendAsync(
        IMailNotifiable recipient,
        IMailNotification notification,
        CancellationToken ct = default)
    {
        var payloadResult = notification.ToMail(recipient);

        return payloadResult.IsFailure
            ? payloadResult.Error
            : await sender.SendAsync(payloadResult.Value, ct);
    }

    public Task<Result> SendAsync(INotifiable recipient, IMailNotification notification, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}