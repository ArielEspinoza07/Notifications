using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Notifications.SignalR;

using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

using NSubstitute;

namespace ArielEspinoza.Notifications.SignalR.Tests;

public sealed class SignalRBroadcasterTests
{
    public sealed class TestHub : Hub;

    [Fact]
    public async Task BroadcastAsync_ShouldRouteEachTargetToCorrespondingHubClients()
    {
        var hubContext = Substitute.For<IHubContext<TestHub>>();
        var clients = Substitute.For<IHubClients>();
        var userProxy = Substitute.For<IClientProxy>();
        var groupProxy = Substitute.For<IClientProxy>();
        var connectionProxy = Substitute.For<ISingleClientProxy>();
        var allProxy = Substitute.For<IClientProxy>();

        var userId = new GuidNotifiableIdentifier(Guid.NewGuid());
        clients.User(userId.Value).Returns(userProxy);
        clients.Group("admins").Returns(groupProxy);
        clients.Client("conn-123").Returns(connectionProxy);
        clients.All.Returns(allProxy);
        hubContext.Clients.Returns(clients);

        var broadcaster = new SignalRBroadcaster<TestHub>(
            hubContext,
            Options.Create(new SignalRNotificationOptions { ClientMethodName = "OnNotify" }));

        BroadcastTarget[] targets =
        [
            new BroadcastTarget.User(userId),
            new BroadcastTarget.Group("admins"),
            new BroadcastTarget.Connection("conn-123"),
            new BroadcastTarget.All()
        ];

        var payload = new BroadcastNotificationPayload("Title", "Body");

        var result = await broadcaster.BroadcastAsync(targets, payload);

        Assert.True(result.IsSuccess);
        await userProxy.Received(1).SendCoreAsync("OnNotify", Arg.Is<object?[]>(a => Equals(a[0], payload)), Arg.Any<CancellationToken>());
        await groupProxy.Received(1).SendCoreAsync("OnNotify", Arg.Is<object?[]>(a => Equals(a[0], payload)), Arg.Any<CancellationToken>());
        await connectionProxy.Received(1).SendCoreAsync("OnNotify", Arg.Is<object?[]>(a => Equals(a[0], payload)), Arg.Any<CancellationToken>());
        await allProxy.Received(1).SendCoreAsync("OnNotify", Arg.Is<object?[]>(a => Equals(a[0], payload)), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BroadcastAsync_WhenSendingFails_ShouldLogTheExceptionAndReturnAGenericFailure()
    {
        var proxy = Substitute.For<IClientProxy>();
        proxy.SendCoreAsync(Arg.Any<string>(), Arg.Any<object?[]>(), Arg.Any<CancellationToken>())
            .Returns<Task>(_ => throw new InvalidOperationException("Redis backplane at 10.0.0.5 is down"));
        var hubContext = Substitute.For<IHubContext<TestHub>>();
        hubContext.Clients.All.Returns(proxy);
        var logger = new FakeLogger<SignalRBroadcaster<TestHub>>();
        var broadcaster = new SignalRBroadcaster<TestHub>(
            hubContext, Options.Create(new SignalRNotificationOptions()), logger);

        var result = await broadcaster.BroadcastAsync([new BroadcastTarget.All()], new BroadcastNotificationPayload("Title"));

        Assert.Equal("Notifications.SignalR.BroadcastFailed", result.Error.Code);
        Assert.DoesNotContain("10.0.0.5", result.Error.Message, StringComparison.Ordinal);
        var log = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Error, log.Level);
        Assert.IsType<InvalidOperationException>(log.Exception);
    }
}