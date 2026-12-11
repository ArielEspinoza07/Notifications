using ArielEspinoza.Notifications.Abstractions;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>Registers the EF Core notification channel.</summary>
public static class NotificationBuilderExtensions
{
    /// <summary>
    /// Registers <see cref="EfCoreNotificationChannel"/>, storing records with <typeparamref name="TDbContext"/>, and
    /// <see cref="INotificationInbox"/> to read and mark them. The
    /// context must map <see cref="NotificationRecord"/>, e.g. with
    /// <see cref="ModelBuilderExtensions.ApplyNotificationsConfiguration"/>.
    /// </summary>
    /// <typeparam name="TDbContext">The application's <c>DbContext</c>, registered separately.</typeparam>
    /// <param name="builder">The notification builder.</param>
    /// <param name="configureOptions">Configures the channel; optional.</param>
    /// <returns>The same <paramref name="builder"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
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
        builder.Services.TryAddScoped<INotificationInbox, EfCoreNotificationInbox<TDbContext>>();
        builder.AddChannel<EfCoreNotificationChannel>();

        return builder;
    }
}