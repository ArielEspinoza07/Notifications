using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Slack;

/// <summary>Posts messages with the Slack Web API (<c>chat.postMessage</c>) and the configured bot token.</summary>
public interface ISlackSender
{
    /// <summary>Posts a message to a channel.</summary>
    /// <param name="channel">A channel ID, a channel name such as <c>#alerts</c>, or a user ID.</param>
    /// <param name="message">The message; its <see cref="SlackMessage.Channel"/> is ignored.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success, a <c>Notifications.Slack.RateLimited</c> failure when Slack throttles the app, or a
    /// <c>Notifications.Slack.SendFailed</c> failure: Slack rejected the message (its error code, such as
    /// <c>channel_not_found</c>, is in the message) or could not be reached. Failures are logged.
    /// </returns>
    Task<Result> SendAsync(string channel, SlackMessage message, CancellationToken ct = default);
}