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

        return new SiteConfiguration
        {
            SourceDirectory = Path.GetFullPath(_sourceDirectory),
            OutputDirectory = Path.GetFullPath(_outputDirectory),
            ThemeDirectory = Path.GetFullPath(_themeDirectory),
            SiteTitle = _title,
            SiteDescription = _description,
            ThemeManifest = themeManifestLoader.Load(Path.GetFullPath(_themeDirectory)),
            PdfExport = _pdfExport,
            FixMarkdownLinksOnDisk = _fixMarkdownLinksOnDisk
        };
    }
}
