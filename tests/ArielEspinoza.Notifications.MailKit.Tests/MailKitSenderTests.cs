using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.MailKit.Tests;

public sealed class MailKitSenderTests
{
    // Port 9 (discard) on localhost: a sender that tries to connect fails instead of sending anything.
    private static readonly MailKitOptions Options = new() { Host = "localhost", Port = 9, FromAddress = "from@test.com" };

    [Fact]
    public async Task SendAsync_WithInvalidRecipientAddress_ShouldReturnValidationErrorWithoutConnecting()
    {
        var sender = new MailKitSender(Microsoft.Extensions.Options.Options.Create(Options));

        var result = await sender.SendAsync(new MailNotificationPayload(new RawEmail("not an email"), "Subject", "<p>Body</p>"));

        Assert.Equal("Notifications.MailKit.InvalidAddress", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public async Task SendAsync_WithoutHost_ShouldReturnConfigurationError()
    {
        var sender = new MailKitSender(Microsoft.Extensions.Options.Options.Create(new MailKitOptions { FromAddress = "from@test.com" }));

        var result = await sender.SendAsync(new MailNotificationPayload(new RawEmail("to@test.com"), "Subject", "<p>Body</p>"));

        Assert.Equal("Notifications.MailKit.InvalidConfiguration", result.Error.Code);
    }

    // IEmail implementations other than EmailAddress are not validated.
    private sealed record RawEmail(string Value) : IEmail;
}