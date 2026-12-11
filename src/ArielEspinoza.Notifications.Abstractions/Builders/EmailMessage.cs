using ArielEspinoza.Notifications.Abstractions.Payloads;

namespace ArielEspinoza.Notifications.Abstractions.Builders;

/// <summary>
/// An email built and validated by <see cref="EmailMessageBuilder"/>; start with <see cref="ToRecipient"/>.
/// </summary>
public sealed record EmailMessage : IMailNotificationPayload
{
    /// <inheritdoc/>
    public IEmail ToEmail { get; }

    /// <inheritdoc/>
    public string Subject { get; }

    /// <inheritdoc/>
    public string HtmlBody { get; }

    /// <inheritdoc/>
    public string? TextBody { get; }

    /// <inheritdoc/>
    public IReadOnlyList<IEmail> Cc { get; }

    /// <inheritdoc/>
    public IReadOnlyList<IEmail> Bcc { get; }

    /// <inheritdoc/>
    public IReadOnlyList<IEmail> ReplyTo { get; }

    // Only EmailMessageBuilder.Build creates it, after validating.
    internal EmailMessage(
        IEmail toEmail,
        string subject,
        string htmlBody,
        string? textBody,
        IReadOnlyList<IEmail> cc,
        IReadOnlyList<IEmail> bcc,
        IReadOnlyList<IEmail> replyTo)
    {
        ToEmail = toEmail;
        Subject = subject;
        HtmlBody = htmlBody;
        TextBody = textBody;
        Cc = cc;
        Bcc = bcc;
        ReplyTo = replyTo;
    }

    /// <summary>Starts building an email.</summary>
    /// <param name="to">The recipient address.</param>
    /// <returns>A builder for the rest of the email.</returns>
    public static EmailMessageBuilder ToRecipient(IEmail to) => new(to);
}