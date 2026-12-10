using ArielEspinoza.Notifications.Abstractions;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ArielEspinoza.Notifications;

/// <summary>
/// Registers notification channels; returned by <see cref="ServiceCollectionExtensions.AddNotifications"/>. Channel
/// packages add their own methods, such as <c>AddMailKit</c>, <c>AddEntityFrameworkCore</c> or <c>AddSignalR</c>.
/// </summary>
/// <param name="services">The service collection.</param>
public sealed class NotificationBuilder(IServiceCollection services)
{
    /// <summary>The service collection, for channel packages that register their own services.</summary>
    public IServiceCollection Services { get; } = services;

    /// <summary>Registers a channel with a scoped lifetime. A channel already registered is not added again.</summary>
    /// <typeparam name="TChannel">The channel type.</typeparam>
    /// <returns>This builder, for chaining.</returns>
    public NotificationBuilder AddChannel<TChannel>()
        where TChannel : class, INotificationChannel
    {
        // A channel registered twice would send every notification twice.
        Services.TryAddEnumerable(ServiceDescriptor.Scoped<INotificationChannel, TChannel>());

        return this;
    }
}