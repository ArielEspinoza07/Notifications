using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.SignalR;

public static class NotificationBuilderExtensions
{
    public static NotificationBuilder AddSignalR<THub>(
        this NotificationBuilder builder,
        Action<SignalRNotificationOptions>? configureOptions = null)
        where THub : Hub
    {
        ArgumentNullException.ThrowIfNull(builder);

        if (configureOptions is not null)
        {
            builder.Services.Configure(configureOptions);
        }
        else
        {
            builder.Services.AddOptions<SignalRNotificationOptions>();
        }

        builder.Services.TryAddScoped<ISignalRBroadcaster, SignalRBroadcaster<THub>>();
        builder.AddChannel<SignalRNotificationChannel>();

        return builder;
    }
}