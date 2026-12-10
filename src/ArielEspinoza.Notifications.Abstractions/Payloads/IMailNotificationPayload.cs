namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public interface IMailNotificationPayload
{
    IEmail ToEmail { get; }
    string Subject { get; }
    string HtmlBody { get; }
    IReadOnlyList<IEmail> Cc { get; }
    IReadOnlyList<IEmail> Bcc { get; }
};