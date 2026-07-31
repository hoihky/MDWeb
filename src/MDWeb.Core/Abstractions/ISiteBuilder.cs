using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Builder pattern: fluent configuration of site generation options.
/// </summary>
public interface ISiteBuilder
{
    ISiteBuilder WithSource(string sourceDirectory);
    ISiteBuilder WithOutput(string outputDirectory);
    ISiteBuilder WithTheme(string themeDirectory);
    ISiteBuilder WithTitle(string title);
    ISiteBuilder WithDescription(string description);
    ISiteBuilder WithPdfExport(string? outputFilePath, bool pdfOnly = false);
    ISiteBuilder WithFixMarkdownLinksOnDisk(bool fixOnDisk);
    ISiteBuilder WithFooter(string? footerHtml);
    ISiteBuilder WithFooterFile(string? footerFilePath);
    SiteConfiguration Build();
}
