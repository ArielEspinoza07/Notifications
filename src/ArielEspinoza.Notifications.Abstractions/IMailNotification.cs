using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A notification sent by email to <see cref="IMailNotifiable"/> recipients.</summary>
public interface IMailNotification : INotification
{
    /// <summary>Builds the email for a recipient, usually with <see cref="Builders.EmailMessage"/>.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The email, or the validation error that prevents building it.</returns>
    Result<IMailNotificationPayload> ToMail(IMailNotifiable recipient);
}