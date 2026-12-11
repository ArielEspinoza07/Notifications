using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions;

/// <summary>A notification sent as a Slack message.</summary>
public interface ISlackNotification : INotification
{
    /// <summary>Builds the Slack message for a recipient.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <returns>The message, or an error that is returned instead of sending.</returns>
    Result<SlackMessage> ToSlack(ISlackNotifiable recipient);
}