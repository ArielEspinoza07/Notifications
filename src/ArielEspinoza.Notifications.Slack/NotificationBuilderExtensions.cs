using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Notifications.Slack;

/// <summary>Registers the Slack channel.</summary>
public static class NotificationBuilderExtensions
{
    /// <summary>
    /// Registers <see cref="SlackNotificationChannel"/> and its sender, a typed <see cref="HttpClient"/> for the Slack
    /// Web API. The options are validated when the app starts: <see cref="SlackOptions.BotToken"/> is required.
    /// </summary>
    /// <param name="builder">The notification builder.</param>
    /// <param name="configureOptions">Configures the Slack settings.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="builder"/> or <paramref name="configureOptions"/> is <see langword="null"/>.
    /// </exception>
    public static NotificationBuilder AddSlack(
        this NotificationBuilder builder,
        Action<SlackOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(configureOptions);

        builder.Services.AddOptions<SlackOptions>()
            .Configure(configureOptions)
            .Validate(o => !string.IsNullOrWhiteSpace(o.BotToken), "Slack BotToken is required.")
            .ValidateOnStart();
        builder.Services.AddHttpClient<ISlackSender, SlackSender>(client =>
            client.BaseAddress = new Uri(SlackSender.BaseAddress));
        builder.AddChannel<SlackNotificationChannel>();

        return builder;
    }
}