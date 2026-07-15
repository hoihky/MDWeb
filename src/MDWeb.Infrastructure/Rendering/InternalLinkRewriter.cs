using AngleSharp.Html.Parser;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Rewrites anchor href attributes to resolved internal page paths.
/// </summary>
public sealed class InternalLinkRewriter : ILinkRewriter
{
    private readonly HtmlParser _parser = new();

    public string Rewrite(string html, string currentPageOutputPath, IReadOnlyList<MarkdownPage> allPages)
    {
        if (string.IsNullOrWhiteSpace(html) || allPages.Count == 0)
        {
            return html;
        }

        var index = LinkTargetIndex.FromPages(allPages);
        var document = _parser.ParseDocument($"<body>{html}</body>");
        var changed = false;

        foreach (var anchor in document.QuerySelectorAll("a[href]"))
        {
            var href = anchor.GetAttribute("href");
            if (string.IsNullOrWhiteSpace(href))
            {
                continue;
            }

            var rewritten = index.Resolve(currentPageOutputPath, href);
            if (rewritten is not null && !rewritten.Equals(href, StringComparison.Ordinal))
            {
                anchor.SetAttribute("href", rewritten);
                changed = true;
            }
        }

        if (!changed)
        {
            return html;
        }

        return document.Body?.InnerHtml ?? html;
    }
}
