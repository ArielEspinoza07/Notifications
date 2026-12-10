using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Notifications.SignalR;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using NSubstitute;

namespace ArielEspinoza.Notifications.SignalR.Tests;

public sealed class SignalRNotificationChannelTests
{
    [Fact]
    public async Task SendAsync_WithBroadcastNotification_ShouldInvokeBroadcaster()
    {
        var broadcaster = Substitute.For<ISignalRBroadcaster>();
        broadcaster.BroadcastAsync(
                Arg.Any<IEnumerable<BroadcastTarget>>(),
                Arg.Any<IBroadcastNotificationPayload>(),
                Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var channel = new SignalRNotificationChannel(broadcaster);
        var recipient = new BasicNotifiable(Guid.NewGuid());
        var notification = new MultiChannelNotification(BroadcastTitle: "Alert!");

        var result = await ((INotificationChannel)channel).SendAsync(recipient, notification);

        Assert.True(result.IsSuccess);
        await broadcaster.Received(1).BroadcastAsync(
            Arg.Is<IEnumerable<BroadcastTarget>>(t => t.Contains(new BroadcastTarget.User(recipient.Id))),
            Arg.Is<IBroadcastNotificationPayload>(p => p.Title == "Alert!"),
            Arg.Any<CancellationToken>());
    }
}