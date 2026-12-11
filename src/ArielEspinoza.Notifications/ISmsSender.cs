using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications;

/// <summary>
/// Sends SMS through a provider, such as Twilio, Vonage or Amazon SNS. The application implements it and registers it
/// with <see cref="NotificationBuilder.AddSms{TSender}"/>; the implementation reads its own options.
/// </summary>
public interface ISmsSender
{
    /// <summary>Sends an SMS.</summary>
    /// <param name="phone">The number the SMS is sent to.</param>
    /// <param name="message">The message.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, or a failure when the provider rejects the message or cannot be reached. Return failures instead of
    /// throwing: an exception becomes a <c>Notifications.Sms.UnhandledException</c> failure. Let
    /// <see cref="OperationCanceledException"/> propagate when <paramref name="ct"/> is canceled.
    /// </returns>
    Task<Result> SendAsync(IPhoneNumber phone, SmsMessage message, CancellationToken ct = default);
}