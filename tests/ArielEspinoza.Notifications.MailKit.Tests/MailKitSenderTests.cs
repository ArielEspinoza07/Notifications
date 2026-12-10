using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Payloads;
using ArielEspinoza.Results;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.MailKit.Tests;

public sealed class MailKitSenderTests
{
    // Port 9 (discard) on localhost: connecting fails instead of sending anything.
    private static readonly MailKitOptions UnreachableServer = new() { Host = "localhost", Port = 9, FromAddress = "from@test.com" };

    [Fact]
    public async Task SendAsync_WithInvalidRecipientAddress_ShouldReturnValidationErrorWithoutConnecting()
    {
        await using var sender = new MailKitSender(Options.Create(UnreachableServer));

        var result = await sender.SendAsync(new MailNotificationPayload(new RawEmail("not an email"), "Subject", "<p>Body</p>"));

        Assert.Equal("Notifications.MailKit.InvalidAddress", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public async Task SendAsync_WhenTheServerIsUnreachable_ShouldLogTheExceptionAndReturnAGenericFailure()
    {
        var logger = new FakeLogger<MailKitSender>();
        await using var sender = new MailKitSender(Options.Create(UnreachableServer), logger);

        var result = await sender.SendAsync(new MailNotificationPayload(new EmailAddress("to@test.com"), "Subject", "<p>Body</p>"));

        Assert.Equal("Notifications.MailKit.SendFailed", result.Error.Code);
        Assert.Equal("Failed to send the email to 'to@test.com'.", result.Error.Message);
        var log = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Error, log.Level);
        Assert.NotNull(log.Exception);
    }

    [Fact]
    public void AddMailKit_WithMissingSettings_ShouldFailStartupValidation()
    {
        var services = new ServiceCollection();
        services.AddNotifications().AddMailKit(o => o.Port = 0);
        using var provider = services.BuildServiceProvider();

        var exception = Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());

        Assert.Equal(
            [
                "MailKit Host is required.",
                "MailKit FromAddress must be a valid email address, without display name.",
                "MailKit Port must be between 1 and 65535.",
            ],
            exception.Failures);
    }

    [Theory]
    [InlineData("My App <noreply@test.com>")]
    [InlineData("not an email")]
    public void AddMailKit_WithInvalidFromAddress_ShouldFailStartupValidation(string fromAddress)
    {
        var services = new ServiceCollection();
        services.AddNotifications().AddMailKit(o =>
        {
            o.Host = "smtp.test.com";
            o.FromAddress = fromAddress;
        });
        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() => provider.GetRequiredService<IStartupValidator>().Validate());
    }

    [Fact]
    public void AddMailKit_WithValidSettings_ShouldPassStartupValidation()
    {
        var services = new ServiceCollection();
        services.AddNotifications().AddMailKit(o =>
        {
            o.Host = "smtp.test.com";
            o.FromAddress = "noreply@test.com";
        });
        using var provider = services.BuildServiceProvider();

        provider.GetRequiredService<IStartupValidator>().Validate();
    }

    // IEmail implementations other than EmailAddress are not validated.
    private sealed record RawEmail(string Value) : IEmail;
}