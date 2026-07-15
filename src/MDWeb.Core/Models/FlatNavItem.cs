namespace MDWeb.Core.Models;

/// <summary>
/// Flattened navigation entry for simple template rendering.
/// </summary>
public sealed class FlatNavItem
{
    public required string Title { get; init; }
    public string? Url { get; init; }
    public int Depth { get; init; }
    public bool IsActive { get; set; }
    public bool IsGroup { get; init; }
}
