using System.Text.RegularExpressions;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Ensures comparison operators inside HTML code elements remain ASCII text.
/// </summary>
public static partial class CodeSnippetOperatorNormalizer
{
    private static readonly (string Unicode, string Replacement)[] Replacements =
    [
        ("\u2264", "&lt;="), // ≤
        ("\u2265", "&gt;="), // ≥
        ("\u2260", "!="),    // ≠
        ("\u21D0", "&lt;="), // ⇐ (smiley replacement for <=)
        ("\u21D2", "=&gt;"), // ⇒
    ];

    [GeneratedRegex(@"<pre\b[^>]*>\s*<code([^>]*)>([\s\S]*?)</code>\s*</pre>", RegexOptions.IgnoreCase)]
    private static partial Regex PreCodeRegex();

    [GeneratedRegex(@"<code([^>]*)>([\s\S]*?)</code>", RegexOptions.IgnoreCase)]
    private static partial Regex InlineCodeRegex();

    public static string Normalize(string html)
    {
        if (string.IsNullOrEmpty(html))
        {
            return html;
        }

        var placeholders = new List<string>();
        var withPlaceholders = PreCodeRegex().Replace(html, match =>
        {
            var attributes = match.Groups[1].Value;
            var content = NormalizeContent(match.Groups[2].Value);
            var replacement = $"<pre><code{attributes}>{content}</code></pre>";
            placeholders.Add(replacement);
            return $"\0MDWEB_PRE_{placeholders.Count - 1}\0";
        });

        withPlaceholders = InlineCodeRegex().Replace(withPlaceholders, match =>
        {
            var attributes = match.Groups[1].Value;
            var content = NormalizeContent(match.Groups[2].Value);
            return $"<code{attributes}>{content}</code>";
        });

        for (var i = 0; i < placeholders.Count; i++)
        {
            withPlaceholders = withPlaceholders.Replace($"\0MDWEB_PRE_{i}\0", placeholders[i], StringComparison.Ordinal);
        }

        return withPlaceholders;
    }

    private static string NormalizeContent(string content)
    {
        var normalized = content;
        foreach (var (unicode, replacement) in Replacements)
        {
            normalized = normalized.Replace(unicode, replacement, StringComparison.Ordinal);
        }

        return normalized;
    }
}
