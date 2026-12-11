using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Slack;

/// <summary>
/// Posts <see cref="ISlackNotification"/> notifications to <see cref="ISlackNotifiable"/> recipients, including
/// <see cref="SlackRoute"/>; other recipients are skipped. Registered by
/// <see cref="NotificationBuilderExtensions.AddSlack"/>.
/// </summary>
/// <param name="sender">Posts the messages.</param>
public sealed class SlackNotificationChannel(ISlackSender sender)
    : INotificationChannel<ISlackNotification, ISlackNotifiable>
{
    /// <inheritdoc/>
    public string Name => "Slack";

    /// <summary>
    /// Builds the message of the notification and posts it to <see cref="SlackMessage.Channel"/>, or to the recipient's
    /// channel when it is not set.
    /// </summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="ct">Cancels the operation.</param>
    /// <returns>
    /// A success; the error of <see cref="ISlackNotification.ToSlack"/>; a <c>Notifications.Slack.EmptyChannel</c>
    /// validation error when neither the message nor the recipient has a channel; or the sender failure.
    /// </returns>
    public async Task<Result> SendAsync(
        ISlackNotifiable recipient,
        ISlackNotification notification,
        CancellationToken ct = default)
    {
        var messageResult = notification.ToSlack(recipient);
        if (messageResult.IsFailure)
            return messageResult.Error;

        var message = messageResult.Value;

        // SlackMessage guarantees its text and channel; the recipient's channel comes from the app's data.
        var channel = message.Channel ?? recipient.SlackChannel;
        if (string.IsNullOrWhiteSpace(channel))
            return Error.Validation(
                "Notifications.Slack.EmptyChannel",
                $"Recipient '{recipient.Id.Value}' has no Slack channel and the message does not set one.");

        return await sender.SendAsync(channel, message, ct);
    }
}