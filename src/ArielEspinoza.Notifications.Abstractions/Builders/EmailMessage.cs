using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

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

    private EmailMessage(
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

    /// <summary>Builds an <see cref="EmailMessage"/>; <see cref="Build"/> validates it.</summary>
    /// <param name="to">The recipient address.</param>
    public sealed class EmailMessageBuilder(IEmail to)
    {
        private string _subject = string.Empty;
        private string _htmlBody = string.Empty;
        private string? _textBody;
        private readonly List<IEmail> _cc = [];
        private readonly List<IEmail> _bcc = [];
        private readonly List<IEmail> _replyTo = [];

        /// <summary>Sets the subject; surrounding whitespace is trimmed.</summary>
        /// <param name="subject">The subject.</param>
        /// <returns>This builder, for chaining.</returns>
        public EmailMessageBuilder WithSubject(string subject)
        {
            _subject = subject;
            return this;
        }

        /// <summary>Sets the HTML body as is, without encoding.</summary>
        /// <param name="htmlBody">The HTML body.</param>
        /// <returns>This builder, for chaining.</returns>
        public EmailMessageBuilder WithHtmlBody(string htmlBody)
        {
            _htmlBody = htmlBody;
            return this;
        }

        /// <summary>
        /// Sets a plain-text alternative to the HTML body, shown by clients that do not render HTML. Optional, but spam
        /// filters tend to favor emails that include it.
        /// </summary>
        /// <param name="textBody">The plain-text body.</param>
        /// <returns>This builder, for chaining.</returns>
        public EmailMessageBuilder WithTextBody(string textBody)
        {
            _textBody = textBody;
            return this;
        }

        /// <summary>Sets the body from an HTML template, filled with <see cref="EmailTemplateBuilder"/>.</summary>
        /// <remarks>
        /// The template is the HTML itself, not a file path: load it once, e.g. at startup or from an embedded resource,
        /// and reuse it for every email, since <see cref="IMailNotification.ToMail"/> runs once per recipient.
        /// </remarks>
        /// <param name="templateHtml">The template HTML, with <c>{{Key}}</c> placeholders.</param>
        /// <param name="configure">Sets the template placeholders.</param>
        /// <returns>This builder, for chaining.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="templateHtml"/> or <paramref name="configure"/> is <see langword="null"/>.</exception>
        public EmailMessageBuilder WithHtmlTemplate(string templateHtml, Action<EmailTemplateBuilder> configure)
        {
            ArgumentNullException.ThrowIfNull(templateHtml);
            ArgumentNullException.ThrowIfNull(configure);

            var templateBuilder = new EmailTemplateBuilder(templateHtml);
            configure(templateBuilder);
            _htmlBody = templateBuilder.Render();
            return this;
        }

        /// <summary>Adds a carbon copy address.</summary>
        /// <param name="cc">The address.</param>
        /// <returns>This builder, for chaining.</returns>
        public EmailMessageBuilder AddCc(IEmail cc)
        {
            _cc.Add(cc);
            return this;
        }

        /// <summary>Adds a blind carbon copy address.</summary>
        /// <param name="bcc">The address.</param>
        /// <returns>This builder, for chaining.</returns>
        public EmailMessageBuilder AddBcc(IEmail bcc)
        {
            _bcc.Add(bcc);
            return this;
        }

        /// <summary>Adds an address replies go to instead of the sender, e.g. a support mailbox.</summary>
        /// <param name="replyTo">The address.</param>
        /// <returns>This builder, for chaining.</returns>
        public EmailMessageBuilder AddReplyTo(IEmail replyTo)
        {
            _replyTo.Add(replyTo);
            return this;
        }

        /// <summary>Validates and builds the email.</summary>
        /// <returns>
        /// The email, or a validation error: <c>EmailMessage.EmptySubject</c> or <c>EmailMessage.EmptyBody</c>.
        /// </returns>
        public Result<IMailNotificationPayload> Build()
        {
            if (string.IsNullOrWhiteSpace(_subject))
            {
                return Error.Validation("EmailMessage.EmptySubject", "Subject is required.");
            }

            if (string.IsNullOrWhiteSpace(_htmlBody))
            {
                return Error.Validation("EmailMessage.EmptyBody", "Body is required.");
            }

            return new EmailMessage(
                to,
                _subject.Trim(),
                _htmlBody,
                string.IsNullOrWhiteSpace(_textBody) ? null : _textBody,
                _cc.AsReadOnly(),
                _bcc.AsReadOnly(),
                _replyTo.AsReadOnly());
        }
    }
}