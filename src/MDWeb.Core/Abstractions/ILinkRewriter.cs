using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Rewrites internal HTML links to match actual generated page paths.
/// </summary>
public interface ILinkRewriter
{
    string Rewrite(string html, string currentPageOutputPath, IReadOnlyList<MarkdownPage> allPages);
}
