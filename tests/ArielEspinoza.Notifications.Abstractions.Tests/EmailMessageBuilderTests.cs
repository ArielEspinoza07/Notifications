using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Builders;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class EmailMessageBuilderTests
{
    [Fact]
    public void Build_WithValidData_ShouldReturnSuccessPayload()
    {
        var to = new EmailAddress("to@example.com");
        var cc = new EmailAddress("cc@example.com");
        var bcc = new EmailAddress("bcc@example.com");

        var result = EmailMessage.ToRecipient(to)
            .WithSubject("  Welcome  ")
            .WithHtmlBody("<p>Body</p>")
            .AddCc(cc)
            .AddBcc(bcc)
            .Build();

        Assert.True(result.IsSuccess);
        Assert.Equal(to, result.Value.ToEmail);
        Assert.Equal("Welcome", result.Value.Subject);
        Assert.Equal("<p>Body</p>", result.Value.HtmlBody);
        Assert.Single(result.Value.Cc, cc);
        Assert.Single(result.Value.Bcc, bcc);
    }

    [Fact]
    public void Build_WithEmptySubject_ShouldReturnValidationError()
    {
        var result = EmailMessage.ToRecipient(new EmailAddress("to@example.com"))
            .WithSubject("   ")
            .WithHtmlBody("<p>Body</p>")
            .Build();

        Assert.True(result.IsFailure);
        Assert.Equal("EmailMessage.EmptySubject", result.Error.Code);
    }

    [Fact]
    public void Build_WithEmptyBody_ShouldReturnValidationError()
    {
        var result = EmailMessage.ToRecipient(new EmailAddress("to@example.com"))
            .WithSubject("Subject")
            .Build();

        Assert.True(result.IsFailure);
        Assert.Equal("EmailMessage.EmptyBody", result.Error.Code);
    }
}