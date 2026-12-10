using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

using MailKit;
using MailKit.Net.Smtp;

using Microsoft.Extensions.Options;

using MimeKit;

namespace ArielEspinoza.Notifications.MailKit;

internal sealed class MailKitSender(IOptions<MailKitOptions> options) : IMailKitSender
{
    private readonly MailKitOptions _options = options.Value;

    public async Task<Result> SendAsync(IMailNotificationPayload payload, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.FromAddress))
        {
            return Error.Validation(
                "Notifications.MailKit.InvalidConfiguration",
                "MailKit SMTP Host and FromAddress must be configured.");
        }

        using var message = CreateMimeMessage(payload);

        try
        {
            using var client = new SmtpClient();

            await client.ConnectAsync(_options.Host, _options.Port, _options.SecureSocketOptions, ct);

            if (!string.IsNullOrWhiteSpace(_options.Username))
            {
                await client.AuthenticateAsync(_options.Username, _options.Password ?? string.Empty, ct);
            }

            await client.SendAsync(message, ct);
            await client.DisconnectAsync(quit: true, ct);

            return Result.Success();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return Error.Failure(
                "Notifications.MailKit.SendFailed",
                $"Failed to send email to '{payload.ToEmail.Value}': {ex.Message}");
        }
    }

    private MimeMessage CreateMimeMessage(IMailNotificationPayload payload)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
        message.To.Add(MailboxAddress.Parse(payload.ToEmail.Value));

        foreach (var cc in payload.Cc)
        {
            message.Cc.Add(MailboxAddress.Parse(cc.Value));
        }

        foreach (var bcc in payload.Bcc)
        {
            message.Bcc.Add(MailboxAddress.Parse(bcc.Value));
        }

        message.Subject = payload.Subject;
        message.Body = new BodyBuilder { HtmlBody = payload.HtmlBody }.ToMessageBody();

        return message;
    }
}