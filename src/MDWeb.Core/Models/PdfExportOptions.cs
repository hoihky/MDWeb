namespace MDWeb.Core.Models;

/// <summary>
/// Options for exporting markdown content to a single PDF document.
/// </summary>
public sealed class PdfExportOptions
{
    public bool Enabled { get; init; }
    public bool PdfOnly { get; init; }
    public string? OutputFilePath { get; init; }

    public bool ShouldExport => Enabled || PdfOnly;
    public bool ShouldGenerateSite => !PdfOnly;

    /// <summary>
    /// PDF export via headless browser requires the intermediate HTML site.
    /// </summary>
    public bool RequiresHtmlSite => ShouldExport;

    public static PdfExportOptions Disabled { get; } = new();
}
