using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

using MailKit;
using MailKit.Net.Smtp;

using Microsoft.Extensions.Options;

using MimeKit;

namespace ArielEspinoza.Notifications.MailKit;

// Scoped: one SMTP connection is opened on the first send, reused for the rest of the scope and closed when the
// scope is disposed.
internal sealed class MailKitSender(IOptions<MailKitOptions> options) : IMailKitSender, IDisposable, IAsyncDisposable
{
    private readonly MailKitOptions _options = options.Value;

    // SmtpClient is not thread-safe: concurrent sends in the same scope wait for each other.
    private readonly SemaphoreSlim _lock = new(1, 1);
    private SmtpClient? _client;

    public async Task<Result> SendAsync(IMailNotificationPayload payload, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.FromAddress))
        {
            return Error.Validation(
                "Notifications.MailKit.InvalidConfiguration",
                "MailKit SMTP Host and FromAddress must be configured.");
        }

        var messageResult = CreateMimeMessage(payload);
        if (messageResult.IsFailure)
            return messageResult.Error;

        using var message = messageResult.Value;

        await _lock.WaitAsync(ct);
        try
        {
            var reused = _client is { IsConnected: true };
            try
            {
                await SendWithClientAsync(message, ct);
            }
            catch (Exception ex) when (reused && IsBrokenConnection(ex) && !ct.IsCancellationRequested)
            {
                // Servers close idle connections: retry once on a new connection.
                ResetClient();
                await SendWithClientAsync(message, ct);
            }

            return Result.Success();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            ResetClient();
            throw;
        }
        catch (Exception ex)
        {
            // The connection state is unknown after a failure: the next send opens a new one.
            ResetClient();
            return Error.Failure(
                "Notifications.MailKit.SendFailed",
                $"Failed to send email to '{payload.ToEmail.Value}': {ex.Message}");
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_client is { IsConnected: true } client)
        {
            try
            {
                await client.DisconnectAsync(quit: true);
            }
            catch (Exception ex) when (ex is IOException or ServiceNotConnectedException or SmtpProtocolException)
            {
                // Closing anyway.
            }
        }

        ResetClient();
        _lock.Dispose();
    }

    public void Dispose()
    {
        if (_client is { IsConnected: true } client)
        {
            try
            {
                client.Disconnect(quit: true);
            }
            catch (Exception ex) when (ex is IOException or ServiceNotConnectedException or SmtpProtocolException)
            {
                // Closing anyway.
            }
        }

        ResetClient();
        _lock.Dispose();
    }

    private async Task SendWithClientAsync(MimeMessage message, CancellationToken ct)
    {
        if (_client is not { IsConnected: true })
        {
            ResetClient();
            _client = await ConnectAsync(ct);
        }

        await _client.SendAsync(message, ct);
    }

    private async Task<SmtpClient> ConnectAsync(CancellationToken ct)
    {
        var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(_options.Host, _options.Port, _options.SecureSocketOptions, ct);

            if (!string.IsNullOrWhiteSpace(_options.Username))
            {
                await client.AuthenticateAsync(_options.Username, _options.Password ?? string.Empty, ct);
            }

            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    private void ResetClient()
    {
        _client?.Dispose();
        _client = null;
    }

    // Errors of a connection the server closed, as opposed to commands it rejected (SmtpCommandException).
    private static bool IsBrokenConnection(Exception ex) =>
        ex is IOException or ServiceNotConnectedException or SmtpProtocolException;

    private Result<MimeMessage> CreateMimeMessage(IMailNotificationPayload payload)
    {
        var message = new MimeMessage();

        try
        {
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
        }
        catch (ParseException ex)
        {
            message.Dispose();
            return Error.Validation(
                "Notifications.MailKit.InvalidAddress",
                $"Invalid email address in the notification to '{payload.ToEmail.Value}': {ex.Message}");
        }

        message.Subject = payload.Subject;
        message.Body = new BodyBuilder { HtmlBody = payload.HtmlBody }.ToMessageBody();

        return message;
    }
}