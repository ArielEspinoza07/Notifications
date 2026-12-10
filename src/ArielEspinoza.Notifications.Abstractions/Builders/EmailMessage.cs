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
    public IReadOnlyList<IEmail> Cc { get; }

    /// <inheritdoc/>
    public IReadOnlyList<IEmail> Bcc { get; }

    private EmailMessage(
        IEmail toEmail,
        string subject,
        string htmlBody,
        IReadOnlyList<IEmail> cc,
        IReadOnlyList<IEmail> bcc)
    {
        ToEmail = toEmail;
        Subject = subject;
        HtmlBody = htmlBody;
        Cc = cc;
        Bcc = bcc;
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
        private readonly List<IEmail> _cc = [];
        private readonly List<IEmail> _bcc = [];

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

        /// <summary>Sets the body from an HTML template file, filled with <see cref="EmailTemplateBuilder"/>.</summary>
        /// <param name="templatePath">Path of the template file, read synchronously.</param>
        /// <param name="configure">Sets the template placeholders.</param>
        /// <returns>This builder, for chaining.</returns>
        /// <exception cref="ArgumentException"><paramref name="templatePath"/> is null, empty or whitespace.</exception>
        /// <exception cref="ArgumentNullException"><paramref name="configure"/> is <see langword="null"/>.</exception>
        /// <exception cref="IOException">The template file cannot be read.</exception>
        public EmailMessageBuilder WithTemplate(string templatePath, Action<EmailTemplateBuilder> configure)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(templatePath);
            ArgumentNullException.ThrowIfNull(configure);

            var rawHtml = File.ReadAllText(templatePath);
            var templateBuilder = new EmailTemplateBuilder(rawHtml);
            configure(templateBuilder);
            _htmlBody = templateBuilder.Render();
            return this;
        }

        /// <summary>Sets the body from an HTML template string, filled with <see cref="EmailTemplateBuilder"/>.</summary>
        /// <param name="rawHtml">The template HTML.</param>
        /// <param name="configure">Sets the template placeholders.</param>
        /// <returns>This builder, for chaining.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="rawHtml"/> or <paramref name="configure"/> is <see langword="null"/>.</exception>
        public EmailMessageBuilder WithRawTemplate(string rawHtml, Action<EmailTemplateBuilder> configure)
        {
            ArgumentNullException.ThrowIfNull(rawHtml);
            ArgumentNullException.ThrowIfNull(configure);

            var templateBuilder = new EmailTemplateBuilder(rawHtml);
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
                _cc.AsReadOnly(),
                _bcc.AsReadOnly());
        }
    }
}