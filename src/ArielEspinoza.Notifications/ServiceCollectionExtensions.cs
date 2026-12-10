using ArielEspinoza.Notifications.Abstractions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications;

public static class ServiceCollectionExtensions
{
    public static NotificationBuilder AddNotifications(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<INotificationDispatcher, NotificationDispatcher>();

        return new NotificationBuilder(services);
    }
}