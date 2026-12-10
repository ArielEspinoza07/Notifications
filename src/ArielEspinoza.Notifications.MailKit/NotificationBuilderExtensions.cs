using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.MailKit;

public static class NotificationBuilderExtensions
{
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