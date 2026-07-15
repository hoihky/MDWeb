namespace MDWeb.Core.Models;

/// <summary>
/// A structured document assembled from multiple markdown pages, ready for export.
/// </summary>
public sealed class ComposedDocument
{
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<DocumentSection> Sections { get; init; }
}

/// <summary>
/// One chapter or page within a composed document.
/// </summary>
public sealed class DocumentSection
{
    public required string Title { get; init; }
    public required string HtmlContent { get; init; }
    public string? PartName { get; init; }
}
