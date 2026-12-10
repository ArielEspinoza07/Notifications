namespace ArielEspinoza.Notifications.Abstractions.Payloads;

public sealed record MailNotificationPayload(
    IEmail ToEmail,
    string Subject,
    string HtmlBody,
    IReadOnlyList<IEmail>? Cc = null,
    IReadOnlyList<IEmail>? Bcc = null) : IMailNotificationPayload
{
    IReadOnlyList<IEmail> IMailNotificationPayload.Cc => Cc ?? [];
    IReadOnlyList<IEmail> IMailNotificationPayload.Bcc => Bcc ?? [];
}