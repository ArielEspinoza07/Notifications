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

    /// <summary>
    /// Registers <see cref="SmsNotificationChannel"/> and the application&apos;s <see cref="ISmsSender"/> with a scoped
    /// lifetime. A sender already registered, for example as a typed <see cref="HttpClient"/> with
    /// <c>AddHttpClient&lt;ISmsSender, TSender&gt;()</c>, is kept.
    /// </summary>
    /// <typeparam name="TSender">The sender, which reads its own options, such as the provider credentials.</typeparam>
    /// <returns>This builder, for chaining.</returns>
    public NotificationBuilder AddSms<TSender>()
        where TSender : class, ISmsSender
    {
        Services.TryAddScoped<ISmsSender, TSender>();

        return AddChannel<SmsNotificationChannel>();
    }
}