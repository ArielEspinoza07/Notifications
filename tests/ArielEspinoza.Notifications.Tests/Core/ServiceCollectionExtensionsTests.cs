using ArielEspinoza.Notifications.Abstractions;

using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Notifications.Tests.Core;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddNotifications_ShouldRegisterDispatcher()
    {
        var services = new ServiceCollection();
        services.AddNotifications();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var dispatcher = scope.ServiceProvider.GetService<INotificationDispatcher>();

        Assert.NotNull(dispatcher);
        Assert.IsType<NotificationDispatcher>(dispatcher);
    }
}