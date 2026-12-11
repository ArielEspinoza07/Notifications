using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.EntityFrameworkCore;
using ArielEspinoza.Notifications.Tests.Fakes;
using ArielEspinoza.Results;

using Microsoft.Extensions.Options;

using NSubstitute;

namespace ArielEspinoza.Notifications.EntityFrameworkCore.Tests;

public sealed class EfCoreNotificationChannelTests
{
    [Fact]
    public async Task SendAsync_WithDatabaseNotification_ShouldSerializeDataAndSaveRecord()
    {
        var store = Substitute.For<INotificationStore>();
        store.SaveAsync(Arg.Any<NotificationRecord>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var options = Options.Create(new EfCoreNotificationOptions());
        var channel = new EfCoreNotificationChannel(store, options);
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));
        var notification = new MultiChannelNotification(Kind: "InvoicePaid", Data: new { InvoiceId = 42 });

        var result = await ((INotificationChannel)channel).SendAsync(recipient, notification);

        Assert.True(result.IsSuccess);
        await store.Received(1).SaveAsync(
            Arg.Is<NotificationRecord>(r =>
                r.RecipientId == recipient.Id.Value &&
                r.Kind == "InvoicePaid" &&
                r.DataJson != null &&
                r.DataJson.Contains("\"invoiceId\":42")),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WithOnDemandRecipient_ShouldNotStoreTheNotification()
    {
        var store = Substitute.For<INotificationStore>();
        var channel = new EfCoreNotificationChannel(store, Options.Create(new EfCoreNotificationOptions()));
        var route = new MailRoute(new EmailAddress("sales@example.com"));

        var result = await ((INotificationChannel)channel).SendAsync(route, new MultiChannelNotification());

        Assert.True(result.IsSuccess);
        await store.DidNotReceive().SaveAsync(Arg.Any<NotificationRecord>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendAsync_WhenToDatabaseFails_ShouldReturnItsErrorWithoutStoring()
    {
        var store = Substitute.For<INotificationStore>();
        var channel = new EfCoreNotificationChannel(store, Options.Create(new EfCoreNotificationOptions()));
        var recipient = new BasicNotifiable(new GuidNotifiableIdentifier(Guid.NewGuid()));

        var result = await ((INotificationChannel)channel).SendAsync(recipient, new FailingDatabaseNotification());

        Assert.True(result.IsFailure);
        Assert.Equal("Order.MissingData", result.Error.Code);
        await store.DidNotReceive().SaveAsync(Arg.Any<NotificationRecord>(), Arg.Any<CancellationToken>());
    }

    private sealed class FailingDatabaseNotification : IDatabaseNotification
    {
        public Result<IDatabaseNotificationPayload> ToDatabase(INotifiable recipient)
            => Error.Validation("Order.MissingData", "The order has no data.");
    }
}