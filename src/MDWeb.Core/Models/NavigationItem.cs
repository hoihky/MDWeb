namespace MDWeb.Core.Models;

/// <summary>
/// Navigation tree item for sidebar rendering.
/// </summary>
public sealed class NavigationItem
{
    public required string Title { get; init; }
    public string? Url { get; init; }
    public bool IsActive { get; set; }
    public List<NavigationItem> Children { get; } = [];
}
