using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications;

/// <summary>
/// Sends <see cref="ISmsNotification"/> notifications to <see cref="ISmsNotifiable"/> recipients, including
/// <see cref="SmsRoute"/>, through the application&apos;s <see cref="ISmsSender"/>; other recipients are skipped.
/// Registered by <see cref="NotificationBuilder.AddSms{TSender}"/>.
/// </summary>
/// <param name="sender">Sends the messages.</param>
public sealed class SmsNotificationChannel(ISmsSender sender)
    : INotificationChannel<ISmsNotification, ISmsNotifiable>
{
    /// <inheritdoc/>
    public string Name => "Sms";

    /// <summary>Builds the SMS of the notification and sends it to the recipient&apos;s phone.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success; the error of <see cref="ISmsNotification.ToSms"/>; a <c>Notifications.Sms.MissingPhone</c> validation
    /// error when the recipient has no phone; or the sender failure.
    /// </returns>
    public async Task<Result> SendAsync(
        ISmsNotifiable recipient,
        ISmsNotification notification,
        CancellationToken ct = default)
    {
        // The phone comes from the app's data, such as a customer saved without one.
        var phone = recipient.Phone;
        if (string.IsNullOrWhiteSpace(phone?.Value))
            return Error.Validation(
                "Notifications.Sms.MissingPhone",
                $"Recipient '{recipient.Id.Value}' has no phone number.");

        var messageResult = notification.ToSms(recipient);

        return messageResult.IsFailure
            ? messageResult.Error
            : await sender.SendAsync(phone, messageResult.Value, ct);
    }
}