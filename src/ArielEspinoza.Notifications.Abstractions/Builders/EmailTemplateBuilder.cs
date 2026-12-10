using System.Net;
using System.Text;

namespace ArielEspinoza.Notifications.Abstractions.Builders;

public sealed class EmailTemplateBuilder(string rawHtmlTemplate)
{
    private readonly Dictionary<string, string> _tokens = [];

    public EmailTemplateBuilder WithVariable(string key, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        _tokens[key] = WebUtility.HtmlEncode(value);
        return this;
    }

    public EmailTemplateBuilder WithRawHtml(string key, string htmlFragment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        _tokens[key] = htmlFragment;
        return this;
    }

    public string Render()
    {
        var sb = new StringBuilder(rawHtmlTemplate);

        foreach (var (key, value) in _tokens)
        {
            sb.Replace($"{{{{{key}}}}}", value);
        }

        return sb.ToString();
    }
}