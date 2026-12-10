using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Notifications.Tests.Fakes;

using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Notifications.MailKit.Tests;

public sealed class MailKitSenderConnectionTests
{
    [Fact]
    public async Task SendAsync_SeveralEmails_ShouldReuseOneConnectionAndQuitOnDispose()
    {
        await using var server = new FakeSmtpServer();

        await using (var sender = CreateSender(server))
        {
            for (var i = 0; i < 3; i++)
                Assert.True((await sender.SendAsync(Payload())).IsSuccess);
        }

        Assert.Equal(3, server.Messages);
        Assert.Equal(1, server.Connections);
        await WaitUntilAsync(() => server.Quits == 1);
    }

    [Fact]
    public async Task SendAsync_WhenTheServerDroppedTheConnection_ShouldReconnectOnce()
    {
        await using var server = new FakeSmtpServer();
        await using var sender = CreateSender(server);

        Assert.True((await sender.SendAsync(Payload())).IsSuccess);
        server.DropConnections();
        var result = await sender.SendAsync(Payload());

        Assert.True(result.IsSuccess, result.Error.Message);
        Assert.Equal(2, server.Messages);
        Assert.Equal(2, server.Connections);
    }

    [Fact]
    public async Task Dispatcher_ToSeveralRecipients_ShouldUseOneConnectionPerScope()
    {
        await using var server = new FakeSmtpServer();
        var services = new ServiceCollection();
        services.AddNotifications().AddMailKit(o =>
        {
            var options = server.Options();
            o.Host = options.Host;
            o.Port = options.Port;
            o.SecureSocketOptions = options.SecureSocketOptions;
            o.FromAddress = options.FromAddress;
        });
        await using var provider = services.BuildServiceProvider();

        await using (var scope = provider.CreateAsyncScope())
        {
            var recipients = Enumerable.Range(0, 5)
                .Select(i => new MailNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()), new EmailAddress($"user{i}@test.com")))
                .ToList();

            var result = await scope.ServiceProvider.GetRequiredService<INotificationDispatcher>()
                .SendAsync(recipients, new MailOnlyNotification("Hello", "<p>World</p>"));

            Assert.True(result.IsSuccess, result.Error.Message);
        }

        Assert.Equal(5, server.Messages);
        Assert.Equal(1, server.Connections);
    }

    [Fact]
    public async Task Dispose_WhenDisposedSynchronously_ShouldCloseTheConnection()
    {
        await using var server = new FakeSmtpServer();
        var sender = CreateSender(server);
        Assert.True((await sender.SendAsync(Payload())).IsSuccess);

        sender.Dispose();

        await WaitUntilAsync(() => server.Quits == 1);
    }

    [Fact]
    public async Task SendAsync_WithTextBodyAndReplyTo_ShouldSendThemInTheMessage()
    {
        await using var server = new FakeSmtpServer();
        await using var sender = CreateSender(server);
        var payload = new MailNotificationPayload(
            new EmailAddress("to@test.com"),
            "Subject",
            "<p>Html body</p>",
            TextBody: "Plain body",
            ReplyTo: [new EmailAddress("support@test.com")]);

        Assert.True((await sender.SendAsync(payload)).IsSuccess);

        var mime = Assert.Single(server.ReceivedMessages);
        Assert.Contains("Reply-To: support@test.com", mime, StringComparison.Ordinal);
        Assert.Contains("multipart/alternative", mime, StringComparison.Ordinal);
        Assert.Contains("text/plain", mime, StringComparison.Ordinal);
        Assert.Contains("Plain body", mime, StringComparison.Ordinal);
        Assert.Contains("text/html", mime, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendAsync_WithoutTextBody_ShouldSendOnlyHtml()
    {
        await using var server = new FakeSmtpServer();
        await using var sender = CreateSender(server);

        Assert.True((await sender.SendAsync(Payload())).IsSuccess);

        var mime = Assert.Single(server.ReceivedMessages);
        Assert.DoesNotContain("text/plain", mime, StringComparison.Ordinal);
        Assert.DoesNotContain("Reply-To", mime, StringComparison.Ordinal);
    }

    private static MailKitSender CreateSender(FakeSmtpServer server) =>
        new(Microsoft.Extensions.Options.Options.Create(server.Options()));

    private static MailNotificationPayload Payload() =>
        new(new EmailAddress("to@test.com"), "Subject", "<p>Body</p>");

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 100 && !condition(); i++)
            await Task.Delay(20);

        Assert.True(condition());
    }
}