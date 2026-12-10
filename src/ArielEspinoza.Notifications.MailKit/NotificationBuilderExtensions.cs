using System.Net.Mail;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.MailKit;

/// <summary>Registers the MailKit email channel.</summary>
public static class NotificationBuilderExtensions
{
    /// <summary>
    /// Registers <see cref="MailKitNotificationChannel"/> and its SMTP sender. The options are validated when the app
    /// starts: <see cref="MailKitOptions.Host"/> and a valid <see cref="MailKitOptions.FromAddress"/> are required, and
    /// <see cref="MailKitOptions.Port"/> must be between 1 and 65535.
    /// </summary>
    /// <param name="builder">The notification builder.</param>
    /// <param name="configureOptions">Configures the SMTP settings.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="builder"/> or <paramref name="configureOptions"/> is <see langword="null"/>.
    /// </exception>
    public static NotificationBuilder AddMailKit(
        this NotificationBuilder builder,
        Action<MailKitOptions> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(configureOptions);

        builder.Services.AddOptions<MailKitOptions>()
            .Configure(configureOptions)
            .Validate(o => !string.IsNullOrWhiteSpace(o.Host), "MailKit Host is required.")
            .Validate(o => IsBareAddress(o.FromAddress), "MailKit FromAddress must be a valid email address, without display name.")
            .Validate(o => o.Port is > 0 and <= 65535, "MailKit Port must be between 1 and 65535.")
            .ValidateOnStart();
        builder.Services.TryAddScoped<IMailKitSender, MailKitSender>();
        builder.AddChannel<MailKitNotificationChannel>();

        return builder;
    }

    // The display name has its own option, FromName.
    private static bool IsBareAddress(string value) =>
        MailAddress.TryCreate(value, out var address) && address.Address == value;
}