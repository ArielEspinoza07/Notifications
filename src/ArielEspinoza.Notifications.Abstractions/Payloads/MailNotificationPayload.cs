namespace ArielEspinoza.Notifications.Abstractions.Payloads;

/// <summary>
/// An email built without validation. Prefer <see cref="Builders.EmailMessage"/>, which requires a subject and a body.
/// </summary>
/// <param name="ToEmail">The recipient address.</param>
/// <param name="Subject">The subject.</param>
/// <param name="HtmlBody">The HTML body.</param>
/// <param name="Cc">Carbon copy addresses; none when <see langword="null"/>.</param>
/// <param name="Bcc">Blind carbon copy addresses; none when <see langword="null"/>.</param>
/// <param name="TextBody">A plain-text alternative to the HTML body; only HTML when <see langword="null"/>.</param>
/// <param name="ReplyTo">Addresses replies go to; the sender when <see langword="null"/>.</param>
public sealed record MailNotificationPayload(
    IEmail ToEmail,
    string Subject,
    string HtmlBody,
    IReadOnlyList<IEmail>? Cc = null,
    IReadOnlyList<IEmail>? Bcc = null,
    string? TextBody = null,
    IReadOnlyList<IEmail>? ReplyTo = null) : IMailNotificationPayload
{
    IReadOnlyList<IEmail> IMailNotificationPayload.Cc => Cc ?? [];
    IReadOnlyList<IEmail> IMailNotificationPayload.Bcc => Bcc ?? [];
    IReadOnlyList<IEmail> IMailNotificationPayload.ReplyTo => ReplyTo ?? [];
}