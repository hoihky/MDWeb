namespace MDWeb.Core.Models;

/// <summary>
/// Configuration for a static site generation run.
/// </summary>
public sealed class SiteConfiguration
{
    public required string SourceDirectory { get; init; }
    public required string OutputDirectory { get; init; }
    public required string ThemeDirectory { get; init; }
    public string SiteTitle { get; init; } = "Documentation";
    public string SiteDescription { get; init; } = "Generated documentation site";
    public string BaseUrl { get; init; } = "/";
    public string IndexFileName { get; init; } = "index.html";
    public IReadOnlyList<string> ExcludePatterns { get; init; } = ["node_modules", ".git", "bin", "obj"];
    public ThemeManifest ThemeManifest { get; init; } = ThemeManifest.SiteDefault;
    public PdfExportOptions PdfExport { get; init; } = PdfExportOptions.Disabled;

    /// <summary>
    /// When true, normalized <c>.md</c> links are written back to source markdown files on disk.
    /// </summary>
    public bool FixMarkdownLinksOnDisk { get; init; } = true;

    /// <summary>
    /// HTML fragment rendered inside the page footer (default theme <c>doc-footer</c>).
    /// </summary>
    public string FooterHtml { get; init; } = SiteFooterDefaults.Html;
}
