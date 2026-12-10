using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.MailKit;

/// <summary>Registers the MailKit email channel.</summary>
public static class NotificationBuilderExtensions
{
    /// <summary>Registers <see cref="MailKitNotificationChannel"/> and its SMTP sender.</summary>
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

        builder.Services.Configure(configureOptions);
        builder.Services.TryAddScoped<IMailKitSender, MailKitSender>();
        builder.AddChannel<MailKitNotificationChannel>();

        return builder;
    }
}