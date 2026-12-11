using ArielEspinoza.Notifications.Abstractions;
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
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));
        var notification = new MultiChannelNotification(BroadcastTitle: "Alert!");

        var result = await ((INotificationChannel)channel).SendAsync(recipient, notification);

        Assert.True(result.IsSuccess);
        await broadcaster.Received(1).BroadcastAsync(
            Arg.Is<IEnumerable<BroadcastTarget>>(t => t.Contains(new BroadcastTarget.User(recipient.Id))),
            Arg.Is<IBroadcastNotificationPayload>(p => p.Title == "Alert!"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WithOnDemandRecipient_ShouldNotBroadcast()
    {
        var broadcaster = Substitute.For<ISignalRBroadcaster>();
        var channel = new SignalRNotificationChannel(broadcaster);
        var route = new MailRoute(new EmailAddress("sales@example.com"));

        var result = await ((INotificationChannel)channel).SendAsync(route, new MultiChannelNotification());

        Assert.True(result.IsSuccess);
        await broadcaster.DidNotReceive().BroadcastAsync(
            Arg.Any<IEnumerable<BroadcastTarget>>(),
            Arg.Any<IBroadcastNotificationPayload>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenToBroadcastFails_ShouldReturnItsErrorWithoutBroadcasting()
    {
        var broadcaster = Substitute.For<ISignalRBroadcaster>();
        var channel = new SignalRNotificationChannel(broadcaster);
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));

        var result = await ((INotificationChannel)channel).SendAsync(recipient, new FailingBroadcastNotification());

        Assert.True(result.IsFailure);
        Assert.Equal("Order.MissingData", result.Error.Code);
        await broadcaster.DidNotReceive().BroadcastAsync(
            Arg.Any<IEnumerable<BroadcastTarget>>(),
            Arg.Any<IBroadcastNotificationPayload>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenTargetsAreLazy_ShouldCallBroadcastOnOnce()
    {
        var broadcaster = Substitute.For<ISignalRBroadcaster>();
        broadcaster.BroadcastAsync(
                Arg.Any<IEnumerable<BroadcastTarget>>(),
                Arg.Any<IBroadcastNotificationPayload>(),
                Arg.Any<CancellationToken>())
            .Returns(Result.Success());
        var notification = new LazyTargetsNotification();

        var result = await new SignalRNotificationChannel(broadcaster).SendAsync(new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())), notification);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, notification.BroadcastOnCalls);
    }

    private sealed class FailingBroadcastNotification : IBroadcastNotification
    {
        public IEnumerable<BroadcastTarget> BroadcastOn(INotifiable recipient) => [new BroadcastTarget.All()];

        public Result<IBroadcastNotificationPayload> ToBroadcast(INotifiable recipient)
            => Error.Validation("Order.MissingData", "The order has no data.");
    }

    private sealed class LazyTargetsNotification : IBroadcastNotification
    {
        public int BroadcastOnCalls { get; private set; }

        public IEnumerable<BroadcastTarget> BroadcastOn(INotifiable recipient)
        {
            BroadcastOnCalls++;
            return Targets(recipient);
        }

        public Result<IBroadcastNotificationPayload> ToBroadcast(INotifiable recipient) => new BroadcastNotificationPayload("Title");

        private static IEnumerable<BroadcastTarget> Targets(INotifiable recipient)
        {
            yield return new BroadcastTarget.User(recipient.Id);
        }
    }
}