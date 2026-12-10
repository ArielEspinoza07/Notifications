using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Notifications.SignalR;

using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

using NSubstitute;

namespace ArielEspinoza.Notifications.Tests.SignalR;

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

        var userId = Guid.NewGuid();
        clients.User(userId.ToString()).Returns(userProxy);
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
}