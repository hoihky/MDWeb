using System.Text.RegularExpressions;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Rewrites internal markdown links to canonical relative <c>.md</c> paths for source files.
/// </summary>
public sealed partial class MarkdownInternalLinkRewriter : IMarkdownLinkRewriter
{
    [GeneratedRegex(@"\[(?<text>[^\]]*)\]\((?<href>[^)\s""]+)(?:\s+""[^""]*"")?\)", RegexOptions.Compiled)]
    private static partial Regex InlineLinkRegex();

    [GeneratedRegex(@"<a\s+[^>]*href\s*=\s*""(?<href>[^""]+)""[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex HtmlAnchorRegex();

    public string Rewrite(string markdown, string currentPageRelativePath, IReadOnlyList<MarkdownPage> allPages)
    {
        if (string.IsNullOrEmpty(markdown) || allPages.Count == 0)
        {
            return markdown;
        }

        var index = LinkTargetIndex.FromPages(allPages);

        var result = InlineLinkRegex().Replace(markdown, match =>
        {
            var href = match.Groups["href"].Value;
            var rewritten = index.ResolveMarkdownRelative(currentPageRelativePath, href);
            if (rewritten is null || rewritten.Equals(href, StringComparison.Ordinal))
            {
                return match.Value;
            }

            var text = match.Groups["text"].Value;
            return $"[{text}]({rewritten})";
        });

        result = HtmlAnchorRegex().Replace(result, match =>
        {
            var href = match.Groups["href"].Value;
            var rewritten = index.ResolveMarkdownRelative(currentPageRelativePath, href);
            if (rewritten is null || rewritten.Equals(href, StringComparison.Ordinal))
            {
                return match.Value;
            }

            return match.Value.Replace(href, rewritten, StringComparison.Ordinal);
        });

        return result;
    }
}
