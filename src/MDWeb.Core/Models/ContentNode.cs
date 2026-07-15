namespace MDWeb.Core.Models;

/// <summary>
/// Composite pattern: base node in the content tree (folders and pages).
/// </summary>
public abstract class ContentNode
{
    public required string Name { get; init; }
    public required string RelativePath { get; init; }
    public string? Title { get; set; }
    public int Order { get; set; }
}
