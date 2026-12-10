using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class NotificationChannelTests
{
    [Fact]
    public async Task TypedRecipientChannel_WithMatchingNotificationAndRecipient_ShouldHandleIt()
    {
        INotificationChannel channel = new MailChannel();

        var result = await channel.SendAsync(
            new MailNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()), new EmailAddress("user@test.com")),
            new MailOnlyNotification("Hello", "<p>World</p>"));

        Assert.Equal("Mail.Handled", result.Error.Code);
    }

    [Fact]
    public async Task TypedRecipientChannel_WithOtherRecipientOrNotification_ShouldSkipIt()
    {
        INotificationChannel channel = new MailChannel();

        var otherRecipient = await channel.SendAsync(
            new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid())),
            new MailOnlyNotification("Hello", "<p>World</p>"));
        var otherNotification = await channel.SendAsync(
            new MailNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()), new EmailAddress("user@test.com")),
            new DatabaseOnlyNotification());

        Assert.True(otherRecipient.IsSuccess);
        Assert.True(otherNotification.IsSuccess);
    }

    // Implements only the typed overload: no INotifiable overload is required.
    private sealed class MailChannel : INotificationChannel<IMailNotification, IMailNotifiable>
    {
        public string Name => "Mail";

        public Task<Result> SendAsync(IMailNotifiable recipient, IMailNotification notification, CancellationToken ct = default)
            => Task.FromResult<Result>(Error.Failure("Mail.Handled", "Handled."));
    }

    private sealed class DatabaseOnlyNotification : IDatabaseNotification
    {
        public IDatabaseNotificationPayload ToDatabase(INotifiable recipient) => new DatabaseNotificationPayload("Kind");
    }
}