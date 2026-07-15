namespace MDWeb.Core.Models;

/// <summary>
/// Leaf node: a markdown file to be rendered as an HTML page.
/// </summary>
public sealed class MarkdownPage : ContentNode
{
    public required string SourceFilePath { get; init; }
    public string RawMarkdown { get; set; } = string.Empty;
    public string HtmlContent { get; set; } = string.Empty;
    public string OutputRelativePath { get; set; } = string.Empty;
    public Dictionary<string, string> FrontMatter { get; } = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyList<HeadingInfo> TableOfContents { get; set; } = [];
}

public sealed class HeadingInfo
{
    public required string Id { get; init; }
    public required string Text { get; init; }
    public int Level { get; init; }
}
