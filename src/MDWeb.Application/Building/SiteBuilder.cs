using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Application.Building;

/// <summary>
/// Builder pattern: fluent API for configuring site generation.
/// </summary>
public sealed class SiteBuilder(IThemeManifestLoader themeManifestLoader) : ISiteBuilder
{
    private string _sourceDirectory = string.Empty;
    private string _outputDirectory = string.Empty;
    private string _themeDirectory = string.Empty;
    private string _title = "Documentation";
    private string _description = "Generated documentation site";
    private PdfExportOptions _pdfExport = PdfExportOptions.Disabled;
    private bool _fixMarkdownLinksOnDisk = true;
    private string? _footerHtml;
    private string? _footerFilePath;

    public ISiteBuilder WithSource(string sourceDirectory)
    {
        _sourceDirectory = sourceDirectory;
        return this;
    }

    public ISiteBuilder WithOutput(string outputDirectory)
    {
        _outputDirectory = outputDirectory;
        return this;
    }

    public ISiteBuilder WithTheme(string themeDirectory)
    {
        _themeDirectory = themeDirectory;
        return this;
    }

    public ISiteBuilder WithTitle(string title)
    {
        _title = title;
        return this;
    }

    public ISiteBuilder WithDescription(string description)
    {
        _description = description;
        return this;
    }

    public ISiteBuilder WithPdfExport(string? outputFilePath, bool pdfOnly = false)
    {
        _pdfExport = new PdfExportOptions
        {
            Enabled = !pdfOnly,
            PdfOnly = pdfOnly,
            OutputFilePath = outputFilePath
        };
        return this;
    }

    public ISiteBuilder WithFixMarkdownLinksOnDisk(bool fixOnDisk)
    {
        _fixMarkdownLinksOnDisk = fixOnDisk;
        return this;
    }

    public ISiteBuilder WithFooter(string? footerHtml)
    {
        _footerHtml = footerHtml;
        return this;
    }

    public ISiteBuilder WithFooterFile(string? footerFilePath)
    {
        _footerFilePath = footerFilePath;
        return this;
    }

    public SiteConfiguration Build()
    {
        if (string.IsNullOrWhiteSpace(_sourceDirectory))
        {
            throw new InvalidOperationException("Source directory is required.");
        }

        if (string.IsNullOrWhiteSpace(_outputDirectory))
        {
            throw new InvalidOperationException("Output directory is required.");
        }

        if (string.IsNullOrWhiteSpace(_themeDirectory))
        {
            throw new InvalidOperationException("Theme directory is required.");
        }

        var themeDirectory = Path.GetFullPath(_themeDirectory);
        var sourceDirectory = Path.GetFullPath(_sourceDirectory);
        var themeManifest = themeManifestLoader.Load(themeDirectory);

        return new SiteConfiguration
        {
            SourceDirectory = sourceDirectory,
            OutputDirectory = Path.GetFullPath(_outputDirectory),
            ThemeDirectory = themeDirectory,
            SiteTitle = _title,
            SiteDescription = _description,
            ThemeManifest = themeManifest,
            PdfExport = _pdfExport,
            FixMarkdownLinksOnDisk = _fixMarkdownLinksOnDisk,
            FooterHtml = SiteFooterResolver.Resolve(_footerHtml, _footerFilePath)
        };
    }
}
