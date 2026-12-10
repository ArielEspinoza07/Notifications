using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.MailKit;

/// <summary>Sends emails by SMTP with the configured <see cref="MailKitOptions"/>.</summary>
public interface IMailKitSender
{
    /// <summary>
    /// Sends an email. The default implementation is scoped: it opens one SMTP connection on the first send, reuses
    /// it for the rest of the scope, reconnects once if the server closed it, and closes it when the scope is disposed.
    /// </summary>
    /// <param name="payload">The email.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, or an error: <c>Notifications.MailKit.InvalidConfiguration</c> or
    /// <c>Notifications.MailKit.InvalidAddress</c> (validation), <c>Notifications.MailKit.SendFailed</c> (failure).
    /// </returns>
    Task<Result> SendAsync(IMailNotificationPayload payload, CancellationToken ct = default);
}