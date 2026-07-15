namespace MDWeb.Core.Models;

/// <summary>
/// Shared context passed through the generation pipeline.
/// </summary>
public sealed class SiteContext
{
    public required SiteConfiguration Configuration { get; init; }
    public ContentFolder Root { get; set; } = null!;
    public List<MarkdownPage> AllPages { get; } = [];
    public NavigationItem Navigation { get; set; } = null!;
    public MarkdownPage? HomePage { get; set; }
    public string? PdfOutputPath { get; set; }
}
