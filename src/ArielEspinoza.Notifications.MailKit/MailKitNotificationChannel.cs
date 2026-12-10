using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.MailKit;

/// <summary>
/// Sends <see cref="IMailNotification"/> notifications by SMTP to <see cref="IMailNotifiable"/> recipients; other
/// recipients are skipped. Registered by <see cref="NotificationBuilderExtensions.AddMailKit"/>.
/// </summary>
/// <param name="sender">Sends the emails.</param>
public sealed class MailKitNotificationChannel(IMailKitSender sender)
    : INotificationChannel<IMailNotification, IMailNotifiable>
{
    /// <inheritdoc/>
    public string Name => "MailKit";

    /// <summary>Builds the email of the notification and sends it.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>A success, the error of <see cref="IMailNotification.ToMail"/>, or the sender failure.</returns>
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
}