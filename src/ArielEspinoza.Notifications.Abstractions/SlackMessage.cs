namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A Slack message, built by <see cref="ISlackNotification.ToSlack"/>.</summary>
/// <remarks>A record rather than an interface, so new optional properties can be added without breaking anyone.</remarks>
/// <param name="Text">
/// The text, in Slack <c>mrkdwn</c>: <c>*bold*</c>, <c>_italic_</c>, <c>&lt;https://example.com|links&gt;</c>. Required;
/// it is also the text of the push notification.
/// </param>
public sealed record SlackMessage(string Text)
{
    /// <summary>
    /// Sends to this channel instead of <see cref="ISlackNotifiable.SlackChannel"/>; the recipient's channel when
    /// <see langword="null"/>.
    /// </summary>
    public string? Channel { get; init; }
}