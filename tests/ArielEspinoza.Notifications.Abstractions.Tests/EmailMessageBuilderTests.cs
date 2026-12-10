using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.Abstractions.Builders;
using ArielEspinoza.Notifications.Abstractions.Payloads;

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

    [Fact]
    public void WithHtmlTemplate_ShouldRenderTheTemplateAsTheBody()
    {
        var result = EmailMessage.ToRecipient(new EmailAddress("to@example.com"))
            .WithSubject("Subject")
            .WithHtmlTemplate("<p>Hi {{Name}}</p>", tpl => tpl.WithVariable("Name", "<b>Ana</b>"))
            .Build();

        Assert.Equal("<p>Hi &lt;b&gt;Ana&lt;/b&gt;</p>", result.Value.HtmlBody);
    }

    [Fact]
    public void Build_WithTextBodyAndReplyTo_ShouldIncludeThem()
    {
        var support = new EmailAddress("support@example.com");

        var result = EmailMessage.ToRecipient(new EmailAddress("to@example.com"))
            .WithSubject("Subject")
            .WithHtmlBody("<p>Body</p>")
            .WithTextBody("Body")
            .AddReplyTo(support)
            .Build();

        Assert.Equal("Body", result.Value.TextBody);
        Assert.Single(result.Value.ReplyTo, support);
    }

    [Fact]
    public void Build_WithoutTextBodyOrReplyTo_ShouldLeaveThemEmpty()
    {
        var result = EmailMessage.ToRecipient(new EmailAddress("to@example.com"))
            .WithSubject("Subject")
            .WithHtmlBody("<p>Body</p>")
            .Build();

        Assert.Null(result.Value.TextBody);
        Assert.Empty(result.Value.ReplyTo);
    }

    [Fact]
    public void MailNotificationPayload_WithoutTextBodyOrReplyTo_ShouldExposeNoneThroughTheInterface()
    {
        IMailNotificationPayload payload = new MailNotificationPayload(new EmailAddress("to@example.com"), "Subject", "<p>Body</p>");

        Assert.Null(payload.TextBody);
        Assert.Empty(payload.ReplyTo);
    }
}