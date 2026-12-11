namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A Slack message, built by <see cref="ISlackNotification.ToSlack"/>.</summary>
/// <remarks>A record rather than an interface, so new optional properties can be added without breaking anyone.</remarks>
public sealed record SlackMessage
{
    /// <summary>Creates a message.</summary>
    /// <param name="text">The text; see <see cref="Text"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="text"/> is <see langword="null"/>, empty or whitespace.</exception>
    public SlackMessage(string text) => Text = text;

    /// <summary>
    /// The text, in Slack <c>mrkdwn</c>: <c>*bold*</c>, <c>_italic_</c>, <c>&lt;https://example.com|links&gt;</c>. It is
    /// also the text of the push notification.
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

    /// <summary>
    /// Sends to this channel instead of <see cref="ISlackNotifiable.SlackChannel"/>; the recipient's channel when
    /// <see langword="null"/>.
    /// </summary>
    /// <exception cref="ArgumentException">The value is empty or whitespace.</exception>
    public string? Channel
    {
        get;
        init
        {
            if (value is not null)
                ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Channel));

            field = value;
        }
    }
}