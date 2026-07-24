using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Rewrites internal markdown links to canonical relative paths between source files.
/// </summary>
public interface IMarkdownLinkRewriter
{
    string Rewrite(string markdown, string currentPageRelativePath, IReadOnlyList<MarkdownPage> allPages);
}
