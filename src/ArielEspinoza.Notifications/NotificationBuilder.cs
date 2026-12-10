using ArielEspinoza.Notifications.Abstractions;

using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Notifications;

public sealed class NotificationBuilder(IServiceCollection services)
{
    public IServiceCollection Services { get; } = services;

    public NotificationBuilder AddChannel<TChannel>()
        where TChannel : class, INotificationChannel
    {
        Services.AddScoped<INotificationChannel, TChannel>();

        return this;
    }
}