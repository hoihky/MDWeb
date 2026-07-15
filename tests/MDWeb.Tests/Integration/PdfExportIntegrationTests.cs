using MDWeb.Application.Generation;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Export;
using Microsoft.Extensions.DependencyInjection;

namespace MDWeb.Tests.Integration;

public class PdfExportIntegrationTests : IDisposable
{
    private readonly string _sourceDir;
    private readonly string _outputDir;

    public PdfExportIntegrationTests()
    {
        _sourceDir = TestPaths.CreateTempDirectory("pdf-source");
        _outputDir = TestPaths.CreateTempDirectory("pdf-output");

        File.WriteAllText(Path.Combine(_sourceDir, "index.md"), """
            ---
            title: Cover Page
            ---
            # Welcome

            Introduction paragraph.
            """);

        Directory.CreateDirectory(Path.Combine(_sourceDir, "part01"));
        File.WriteAllText(Path.Combine(_sourceDir, "part01", "01-chapter.md"), """
            ---
            title: First Chapter
            order: 1
            ---
            ## Section

            ```csharp
            var x = 1;
            ```

            | Col A | Col B |
            |-------|-------|
            | one   | two   |
            """);
    }

    [Fact]
    public async Task GenerateAsync_PdfOnly_ProducesPdfWithoutHtmlSite()
    {
        var pdfPath = Path.Combine(_outputDir, "book.pdf");
        var provider = TestServiceProvider.Create(TestPaths.DefaultTheme);
        var generator = provider.GetRequiredService<ISiteGenerator>();

        var config = new SiteConfiguration
        {
            SourceDirectory = _sourceDir,
            OutputDirectory = _outputDir,
            ThemeDirectory = TestPaths.DefaultTheme,
            SiteTitle = "Test Book",
            PdfExport = new PdfExportOptions
            {
                PdfOnly = true,
                OutputFilePath = pdfPath
            }
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success, string.Join("; ", result.Errors));
        Assert.Equal(2, result.PagesGenerated);
        Assert.True(File.Exists(pdfPath), "PDF file should exist");
        Assert.True(new FileInfo(pdfPath).Length > 1000, "PDF should have content");
        Assert.True(File.Exists(Path.Combine(_outputDir, "index.html")), "Intermediate HTML site should be generated");
        Assert.True(File.Exists(Path.Combine(_outputDir, PrintHtmlBuilder.PrintFileName)), "Print HTML should be generated");
        Assert.Equal(pdfPath, result.PdfOutputPath);
    }

    [Fact]
    public async Task GenerateAsync_ExportPdfAlongsideSite_ProducesBoth()
    {
        var pdfPath = Path.Combine(_outputDir, "companion.pdf");
        var provider = TestServiceProvider.Create(TestPaths.DefaultTheme);
        var generator = provider.GetRequiredService<ISiteGenerator>();

        var config = new SiteConfiguration
        {
            SourceDirectory = _sourceDir,
            OutputDirectory = _outputDir,
            ThemeDirectory = TestPaths.DefaultTheme,
            SiteTitle = "Test Site",
            PdfExport = new PdfExportOptions
            {
                Enabled = true,
                OutputFilePath = pdfPath
            }
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success, string.Join("; ", result.Errors));
        Assert.True(File.Exists(Path.Combine(_outputDir, "index.html")));
        Assert.True(File.Exists(pdfPath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_sourceDir))
        {
            Directory.Delete(_sourceDir, recursive: true);
        }

        if (Directory.Exists(_outputDir))
        {
            Directory.Delete(_outputDir, recursive: true);
        }
    }
}
