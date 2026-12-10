using ArielEspinoza.Notifications.Abstractions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications;

public sealed class NotificationBuilder(IServiceCollection services)
{
    public IServiceCollection Services { get; } = services;

    public NotificationBuilder AddChannel<TChannel>()
        where TChannel : class, INotificationChannel
    {
        // A channel registered twice would send every notification twice.
        Services.TryAddEnumerable(ServiceDescriptor.Scoped<INotificationChannel, TChannel>());

        return this;
    }
}