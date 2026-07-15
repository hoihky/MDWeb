namespace MDWeb.Core.Models;

/// <summary>
/// Optional theme metadata loaded from <c>theme.json</c> at the theme root.
/// Controls publish profile, template selection, and pipeline behavior.
/// </summary>
public sealed class ThemeManifest
{
    public static ThemeManifest SiteDefault { get; } = new();

    public PublishMode PublishMode { get; init; } = PublishMode.Site;

    /// <summary>Scriban template name (without extension) used to wrap page content.</summary>
    public string LayoutTemplate { get; init; } = "layout";

    /// <summary>Whether theme static assets are copied to the output directory.</summary>
    public bool CopyAssets { get; init; } = true;

    /// <summary>Whether generated pages include sidebar navigation.</summary>
    public bool IncludeNavigation { get; init; } = true;

    /// <summary>Whether generated pages include a table of contents.</summary>
    public bool IncludeTableOfContents { get; init; } = true;

    /// <summary>
    /// When true, wraps output in a minimal HTML document for local browser preview.
    /// WeChat publishing still uses the inner fragment for copy-paste.
    /// </summary>
    public bool IncludePreviewWrapper { get; init; }
}
