using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public static class NotificationBuilderExtensions
{
    public static NotificationBuilder AddEntityFrameworkCore<TDbContext>(
        this NotificationBuilder builder,
        Action<EfCoreNotificationOptions>? configureOptions = null)
        where TDbContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(builder);

        if (configureOptions is not null)
        {
            builder.Services.Configure(configureOptions);
        }
        else
        {
            builder.Services.AddOptions<EfCoreNotificationOptions>();
        }

        builder.Services.TryAddScoped<INotificationStore, EfCoreNotificationStore<TDbContext>>();
        builder.AddChannel<EfCoreNotificationChannel>();

        return builder;
    }
}