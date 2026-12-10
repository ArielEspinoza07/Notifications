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

    /// <summary>Carbon copy addresses.</summary>
    IReadOnlyList<IEmail> Cc { get; }

    /// <summary>Blind carbon copy addresses.</summary>
    IReadOnlyList<IEmail> Bcc { get; }
}