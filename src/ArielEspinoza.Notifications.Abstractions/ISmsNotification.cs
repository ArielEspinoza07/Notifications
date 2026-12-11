using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A notification sent as an SMS to <see cref="ISmsNotifiable"/> recipients.</summary>
public interface ISmsNotification : INotification
{
    /// <summary>Builds the SMS for a recipient.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The message, or an error that is returned instead of sending.</returns>
    Result<SmsMessage> ToSms(ISmsNotifiable recipient);
}