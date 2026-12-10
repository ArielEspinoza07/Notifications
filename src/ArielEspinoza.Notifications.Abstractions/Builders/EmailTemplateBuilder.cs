using System.Net;
using System.Text.RegularExpressions;

namespace ArielEspinoza.Notifications.Abstractions.Builders;

/// <summary>
/// Fills an HTML template whose placeholders are written <c>{{Key}}</c>. Placeholders without a value are kept as is.
/// </summary>
/// <param name="rawHtmlTemplate">The template HTML.</param>
public sealed partial class EmailTemplateBuilder(string rawHtmlTemplate)
{
    private readonly Dictionary<string, string> _tokens = [];

    /// <summary>Sets a placeholder to text, HTML-encoded so user input cannot inject markup.</summary>
    /// <param name="key">The placeholder name, without braces.</param>
    /// <param name="value">The text.</param>
    /// <returns>This builder, for chaining.</returns>
    /// <exception cref="ArgumentException"><paramref name="key"/> is null, empty or whitespace.</exception>
    public EmailTemplateBuilder WithVariable(string key, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        _tokens[key] = WebUtility.HtmlEncode(value);
        return this;
    }

    /// <summary>Sets a placeholder to an HTML fragment, inserted without encoding. Only use trusted HTML.</summary>
    /// <param name="key">The placeholder name, without braces.</param>
    /// <param name="htmlFragment">The HTML fragment.</param>
    /// <returns>This builder, for chaining.</returns>
    /// <exception cref="ArgumentException"><paramref name="key"/> is null, empty or whitespace.</exception>
    public EmailTemplateBuilder WithRawHtml(string key, string htmlFragment)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        _tokens[key] = htmlFragment;
        return this;
    }

    /// <summary>
    /// Replaces the placeholders in a single pass: a value that contains <c>{{OtherKey}}</c> is not replaced again.
    /// </summary>
    /// <returns>The resulting HTML.</returns>
    public string Render() =>
        TokenPattern().Replace(
            rawHtmlTemplate,
            match => _tokens.TryGetValue(match.Groups[1].Value, out var value) ? value ?? string.Empty : match.Value);

    [GeneratedRegex(@"\{\{([^{}]+)\}\}")]
    private static partial Regex TokenPattern();
}