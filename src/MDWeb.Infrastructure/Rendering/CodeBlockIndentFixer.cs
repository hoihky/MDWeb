using System.Text.RegularExpressions;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Fixes spurious leading indentation inside fenced code blocks in generated HTML.
/// </summary>
public static partial class CodeBlockIndentFixer
{
    [GeneratedRegex(@"<pre><code([^>]*)>([\s\S]*?)</code></pre>", RegexOptions.IgnoreCase)]
    private static partial Regex CodeBlockRegex();

    public static string Fix(string html)
    {
        return CodeBlockRegex().Replace(html, static match =>
        {
            var attributes = match.Groups[1].Value;
            var content = match.Groups[2].Value;
            var fixedContent = FixCodeContent(content);
            return $"<pre><code{attributes}>{fixedContent}</code></pre>";
        });
    }

    public static string FixCodeContent(string content)
    {
        if (string.IsNullOrEmpty(content))
        {
            return content;
        }

        var lines = content.Split('\n');
        if (lines.Length < 2)
        {
            return content;
        }

        var continuationIndents = lines.Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Length - line.TrimStart().Length)
            .ToList();

        if (continuationIndents.Count == 0)
        {
            return content;
        }

        var minIndent = continuationIndents.Min();
        if (minIndent == 0)
        {
            return content;
        }

        var result = new List<string> { lines[0] };
        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                result.Add(line);
            }
            else if (line.Length >= minIndent)
            {
                result.Add(line[minIndent..]);
            }
            else
            {
                result.Add(line.TrimStart());
            }
        }

        return string.Join('\n', result);
    }
}
