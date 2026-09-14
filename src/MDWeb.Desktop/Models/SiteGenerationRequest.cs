namespace MDWeb.Desktop.Models;

public sealed class SiteGenerationRequest
{
    public required string SourceDirectory { get; init; }
    public required string OutputDirectory { get; init; }
    public required string ThemeDirectory { get; init; }
    public string SiteTitle { get; init; } = "Documentation";
    public string? Description { get; init; }
    public string? FooterHtml { get; init; }
    public string? FooterFilePath { get; init; }
}
