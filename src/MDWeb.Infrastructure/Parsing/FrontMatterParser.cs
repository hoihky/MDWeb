using System.Text.RegularExpressions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Parsing;

/// <summary>
/// Parses YAML-style front matter from markdown files.
/// </summary>
public static partial class FrontMatterParser
{
    private static readonly Regex FrontMatterRegex = FrontMatterPattern();

    public static (Dictionary<string, string> FrontMatter, string Body) Parse(string markdown)
    {
        var match = FrontMatterRegex.Match(markdown);
        if (!match.Success)
        {
            return (new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), markdown);
        }

        var frontMatter = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in match.Groups["frontmatter"].Value.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var colonIndex = line.IndexOf(':');
            if (colonIndex <= 0) continue;

            var key = line[..colonIndex].Trim();
            var value = line[(colonIndex + 1)..].Trim().Trim('"', '\'');
            frontMatter[key] = value;
        }

        return (frontMatter, match.Groups["body"].Value.TrimStart());
    }

    public static void ApplyToPage(MarkdownPage page)
    {
        var (frontMatter, body) = Parse(page.RawMarkdown);
        foreach (var kvp in frontMatter)
        {
            page.FrontMatter[kvp.Key] = kvp.Value;
        }

        page.RawMarkdown = body;

        if (frontMatter.TryGetValue("title", out var title))
        {
            page.Title = title;
        }

        if (frontMatter.TryGetValue("order", out var orderStr) && int.TryParse(orderStr, out var order))
        {
            page.Order = order;
        }
    }

    [GeneratedRegex(@"^---\s*\n(?<frontmatter>.*?)\n---\s*\n(?<body>.*)$", RegexOptions.Singleline)]
    private static partial Regex FrontMatterPattern();
}
