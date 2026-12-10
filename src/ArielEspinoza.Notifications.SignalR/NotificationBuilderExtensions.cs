using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.SignalR;

/// <summary>Registers the SignalR broadcast channel.</summary>
public static class NotificationBuilderExtensions
{
    /// <summary>
    /// Registers <see cref="SignalRNotificationChannel"/>, broadcasting through <typeparamref name="THub"/>. SignalR
    /// itself must be registered with <c>AddSignalR()</c> and the hub mapped with <c>MapHub</c>.
    /// </summary>
    /// <typeparam name="THub">The hub the clients connect to.</typeparam>
    /// <param name="builder">The notification builder.</param>
    /// <param name="configureOptions">Configures the channel; optional.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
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