using ArielEspinoza.Notifications.Abstractions.Builders;

namespace ArielEspinoza.Notifications.Abstractions.Tests;

public sealed class EmailTemplateBuilderTests
{
    [Fact]
    public void Render_WithVariable_ShouldHtmlEncodeValue()
    {
        var template = "<h1>Hello {{name}}</h1>";
        var builder = new EmailTemplateBuilder(template)
            .WithVariable("name", "<script>alert('xss')</script>");

        var result = builder.Render();

        Assert.Equal("<h1>Hello &lt;script&gt;alert(&#39;xss&#39;)&lt;/script&gt;</h1>", result);
    }

    [Fact]
    public void Render_WithRawHtml_ShouldNotEncodeHtmlFragment()
    {
        var template = "<div>{{content}}</div>";
        var builder = new EmailTemplateBuilder(template)
            .WithRawHtml("content", "<strong>Bold Text</strong>");

        var result = builder.Render();

        Assert.Equal("<div><strong>Bold Text</strong></div>", result);
    }

    [Fact]
    public void Render_WhenAValueContainsAnotherToken_ShouldNotReplaceIt()
    {
        var html = new EmailTemplateBuilder("<p>Hi {{Name}}</p>{{Button}}")
            .WithVariable("Name", "{{Button}}")
            .WithRawHtml("Button", "<a href=\"https://example.com\">Pay</a>")
            .Render();

        Assert.Equal("<p>Hi {{Button}}</p><a href=\"https://example.com\">Pay</a>", html);
    }

    [Fact]
    public void Render_WithUnknownToken_ShouldKeepIt()
    {
        var html = new EmailTemplateBuilder("<p>{{Missing}} {{Name}}</p>").WithVariable("Name", "Ana").Render();

        Assert.Equal("<p>{{Missing}} Ana</p>", html);
    }
}