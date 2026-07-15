namespace MDWeb.Core.Models;

/// <summary>
/// Composite: a folder containing child nodes (pages and sub-folders).
/// </summary>
public sealed class ContentFolder : ContentNode
{
    public List<ContentNode> Children { get; } = [];
}
