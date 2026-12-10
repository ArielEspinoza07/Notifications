using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Builders;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Tests.Fakes;

public sealed record BasicNotifiable(INotifiableIdentifier Id) : INotifiable;

public sealed record MailNotifiable(INotifiableIdentifier Id, IEmail Email) : IMailNotifiable;

public sealed record MultiChannelNotification(
    string Subject = "Test Subject",
    string HtmlBody = "<p>Hello</p>",
    string Kind = "OrderCreated",
    object? Data = null,
    string BroadcastTitle = "New Order")
    : IMailNotification, IDatabaseNotification, IBroadcastNotification
{
    public Result<IMailNotificationPayload> ToMail(IMailNotifiable recipient)
        => EmailMessage.ToRecipient(recipient.Email)
            .WithSubject(Subject)
            .WithHtmlBody(HtmlBody)
            .Build();

    public IDatabaseNotificationPayload ToDatabase(INotifiable recipient)
        => new DatabaseNotificationPayload(Kind, Data);

    public IEnumerable<BroadcastTarget> BroadcastOn(INotifiable recipient)
        => [new BroadcastTarget.User(recipient.Id)];

    public IBroadcastNotificationPayload ToBroadcast(INotifiable recipient)
        => new BroadcastNotificationPayload(BroadcastTitle);
}

public sealed record MailOnlyNotification(string Subject, string Body) : IMailNotification
{
    public Result<IMailNotificationPayload> ToMail(IMailNotifiable recipient)
        => EmailMessage.ToRecipient(recipient.Email)
            .WithSubject(Subject)
            .WithHtmlBody(Body)
            .Build();
}