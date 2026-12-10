using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.MailKit;

/// <summary>Sends emails by SMTP with the configured <see cref="MailKitOptions"/>.</summary>
public interface IMailKitSender
{
    /// <summary>Sends an email, opening one SMTP connection for it.</summary>
    /// <param name="payload">The email.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, or an error: <c>Notifications.MailKit.InvalidConfiguration</c> or
    /// <c>Notifications.MailKit.InvalidAddress</c> (validation), <c>Notifications.MailKit.SendFailed</c> (failure).
    /// </returns>
    Task<Result> SendAsync(IMailNotificationPayload payload, CancellationToken ct = default);
}