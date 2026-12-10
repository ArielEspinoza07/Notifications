using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Notifications.Tests;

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

    [Fact]
    public void AddChannel_CalledTwice_ShouldRegisterTheChannelOnce()
    {
        var services = new ServiceCollection();
        services.AddNotifications().AddChannel<FirstChannel>().AddChannel<FirstChannel>();
        services.AddNotifications().AddChannel<FirstChannel>().AddChannel<SecondChannel>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var channels = scope.ServiceProvider.GetServices<INotificationChannel>().Select(c => c.GetType()).ToList();

        Assert.Equal([typeof(FirstChannel), typeof(SecondChannel)], channels);
    }

    private sealed class FirstChannel : INotificationChannel
    {
        public string Name => "First";

        public Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default)
            => Task.FromResult(Result.Success());
    }

    private sealed class SecondChannel : INotificationChannel
    {
        public string Name => "Second";

        public Task<Result> SendAsync(INotifiable recipient, INotification notification, CancellationToken ct = default)
            => Task.FromResult(Result.Success());
    }
}