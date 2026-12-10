using System.Net;
using System.Text.RegularExpressions;

namespace ArielEspinoza.Notifications.Abstractions.Builders;

public sealed partial class EmailTemplateBuilder(string rawHtmlTemplate)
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

    // Single pass over the template: a value that contains {{token}} is not replaced again.
    public string Render() =>
        TokenPattern().Replace(
            rawHtmlTemplate,
            match => _tokens.TryGetValue(match.Groups[1].Value, out var value) ? value ?? string.Empty : match.Value);

    [GeneratedRegex(@"\{\{([^{}]+)\}\}")]
    private static partial Regex TokenPattern();
}