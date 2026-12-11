using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.MailKit;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using NSubstitute;

namespace ArielEspinoza.Notifications.MailKit.Tests;

public sealed class MailKitNotificationChannelTests
{
    [Fact]
    public async Task SendAsync_WithValidMailNotificationAndRecipient_ShouldInvokeSender()
    {
        var sender = Substitute.For<IMailKitSender>();
        sender.SendAsync(Arg.Any<IMailNotificationPayload>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var channel = new MailKitNotificationChannel(sender);
        var recipient = new MailNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()), new EmailAddress("user@test.com"));
        var notification = new MailOnlyNotification("Hello", "<p>World</p>");

        var result = await ((INotificationChannel)channel).SendAsync(recipient, notification);

        Assert.True(result.IsSuccess);
        await sender.Received(1).SendAsync(
            Arg.Is<IMailNotificationPayload>(p => p.ToEmail.Value == "user@test.com" && p.Subject == "Hello"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WithMailRoute_ShouldSendToTheRouteAddress()
    {
        var sender = Substitute.For<IMailKitSender>();
        sender.SendAsync(Arg.Any<IMailNotificationPayload>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());
        var channel = new MailKitNotificationChannel(sender);
        var route = new MailRoute(new EmailAddress("sales@example.com"));

        var result = await ((INotificationChannel)channel).SendAsync(route, new MailOnlyNotification("Hello", "<p>World</p>"));

        Assert.True(result.IsSuccess);
        await sender.Received(1).SendAsync(
            Arg.Is<IMailNotificationPayload>(p => p.ToEmail.Value == "sales@example.com"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenRecipientIsNotMailNotifiable_ShouldSkipAndReturnSuccess()
    {
        var sender = Substitute.For<IMailKitSender>();
        var channel = new MailKitNotificationChannel(sender);
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));
        var notification = new MailOnlyNotification("Hello", "<p>World</p>");

        var result = await ((INotificationChannel)channel).SendAsync(recipient, notification);

        Assert.True(result.IsSuccess);
        await sender.DidNotReceive().SendAsync(Arg.Any<IMailNotificationPayload>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WithRecipientDeclaredByKey_ShouldInvokeSender()
    {
        var sender = Substitute.For<IMailKitSender>();
        sender.SendAsync(Arg.Any<IMailNotificationPayload>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());
        var channel = new MailKitNotificationChannel(sender);

        var result = await ((INotificationChannel)channel).SendAsync(
            new KeyedCustomer(Guid.NewGuid()), new MailOnlyNotification("Hello", "<p>World</p>"));

        Assert.True(result.IsSuccess);
        await sender.Received(1).SendAsync(
            Arg.Is<IMailNotificationPayload>(p => p.ToEmail.Value == "keyed@test.com"),
            Arg.Any<CancellationToken>());
    }

    private sealed record KeyedCustomer(Guid Id) : IMailNotifiable<Guid>
    {
        public IEmail Email { get; } = new EmailAddress("keyed@test.com");
    }
}