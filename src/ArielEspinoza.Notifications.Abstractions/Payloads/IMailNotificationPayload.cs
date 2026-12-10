namespace ArielEspinoza.Notifications.Abstractions.Payloads;

/// <summary>An email ready to send, as built by <see cref="Builders.EmailMessage"/>.</summary>
public interface IMailNotificationPayload
{
    /// <summary>The recipient address.</summary>
    IEmail ToEmail { get; }

    /// <summary>The subject.</summary>
    string Subject { get; }

    /// <summary>The HTML body.</summary>
    string HtmlBody { get; }

    /// <summary>
    /// A plain-text alternative to <see cref="HtmlBody"/>, for clients that do not render HTML; <see langword="null"/> to
    /// send only HTML. Spam filters tend to favor emails that include it.
    /// </summary>
    string? TextBody { get; }

    /// <summary>Carbon copy addresses.</summary>
    IReadOnlyList<IEmail> Cc { get; }

    /// <summary>Blind carbon copy addresses.</summary>
    IReadOnlyList<IEmail> Bcc { get; }

    /// <summary>Addresses replies go to instead of the sender, e.g. a support mailbox; none to reply to the sender.</summary>
    IReadOnlyList<IEmail> ReplyTo { get; }
}