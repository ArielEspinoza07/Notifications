namespace ArielEspinoza.Notifications.Slack;

/// <summary>Settings of the Slack channel. <see cref="BotToken"/> is required.</summary>
public sealed class SlackOptions
{
    /// <summary>Suggested configuration section: <c>Notifications:Slack</c>.</summary>
    public const string SectionName = "Notifications:Slack";

    /// <summary>
    /// The bot token of your Slack app, starting with <c>xoxb-</c>, with the <c>chat:write</c> scope. Keep it out of
    /// source control, e.g. in user secrets or a key vault.
    /// </summary>
    public string BotToken { get; set; } = string.Empty;
}