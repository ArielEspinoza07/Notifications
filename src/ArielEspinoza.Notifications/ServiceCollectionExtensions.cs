using ArielEspinoza.Notifications.Abstractions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications;

/// <summary>Registers the notification dispatcher in an <see cref="IServiceCollection"/>.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="INotificationDispatcher"/> with a scoped lifetime, once even when called several times.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>A builder to register the channels.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="services"/> is <see langword="null"/>.</exception>
    public static NotificationBuilder AddNotifications(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<INotificationDispatcher, NotificationDispatcher>();

        return new NotificationBuilder(services);
    }
}