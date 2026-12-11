namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>An SMS, built by <see cref="ISmsNotification.ToSms"/>.</summary>
/// <remarks>A record rather than an interface, so new optional properties can be added without breaking anyone.</remarks>
public sealed record SmsMessage
{
    /// <summary>Creates a message.</summary>
    /// <param name="text">The text; see <see cref="Text"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is <see langword="null"/>, empty or whitespace.</exception>
    public SmsMessage(string text) => Text = text;

    /// <summary>
    /// The text. Providers split long texts into several billed segments: 160 characters each, or 70 when the text has
    /// characters outside the GSM-7 alphabet, such as emoji.
    /// </summary>
    /// <exception cref="ArgumentException">The value is <see langword="null"/>, empty or whitespace.</exception>
    public string Text
    {
        get;
        init
        {
            // Validated here and not only in the constructor: a with expression does not call the constructor.
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Text));
            field = value;
        }
    }
}