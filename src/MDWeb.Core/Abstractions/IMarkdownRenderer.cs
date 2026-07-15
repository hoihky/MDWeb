using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Strategy: converts markdown to HTML.
/// </summary>
public interface IMarkdownRenderer
{
    MarkdownRenderResult Render(string markdown);
}

public sealed class MarkdownRenderResult
{
    public required string Html { get; init; }
    public IReadOnlyList<HeadingInfo> Headings { get; init; } = [];
}
