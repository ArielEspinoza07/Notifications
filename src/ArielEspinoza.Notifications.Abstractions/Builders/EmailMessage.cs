using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

namespace ArielEspinoza.Notifications.Abstractions.Builders;

public sealed record EmailMessage : IMailNotificationPayload
{
    public IEmail ToEmail { get; }
    public string Subject { get; }
    public string HtmlBody { get; }
    public IReadOnlyList<IEmail> Cc { get; }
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

    public static EmailMessageBuilder ToRecipient(IEmail to) => new(to);

    public sealed class EmailMessageBuilder(IEmail to)
    {
        private string _subject = string.Empty;
        private string _htmlBody = string.Empty;
        private readonly List<IEmail> _cc = [];
        private readonly List<IEmail> _bcc = [];

        public EmailMessageBuilder WithSubject(string subject)
        {
            _subject = subject;
            return this;
        }

        public EmailMessageBuilder WithHtmlBody(string htmlBody)
        {
            _htmlBody = htmlBody;
            return this;
        }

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

        public EmailMessageBuilder WithRawTemplate(string rawHtml, Action<EmailTemplateBuilder> configure)
        {
            ArgumentNullException.ThrowIfNull(rawHtml);
            ArgumentNullException.ThrowIfNull(configure);

            var templateBuilder = new EmailTemplateBuilder(rawHtml);
            configure(templateBuilder);
            _htmlBody = templateBuilder.Render();
            return this;
        }

        public EmailMessageBuilder AddCc(IEmail cc)
        {
            _cc.Add(cc);
            return this;
        }

        public EmailMessageBuilder AddBcc(IEmail bcc)
        {
            _bcc.Add(bcc);
            return this;
        }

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