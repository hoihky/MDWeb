using MDWeb.Application.Building;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Export;
using MDWeb.Infrastructure.Themes;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Tests.Building;

public class SiteBuilderPdfTests
{
    private static readonly IThemeManifestLoader ManifestLoader =
        new FileSystemThemeManifestLoader(NullLogger<FileSystemThemeManifestLoader>.Instance);

    [Fact]
    public void WithPdfExport_SetsPdfOptions()
    {
        var config = new SiteBuilder(ManifestLoader)
            .WithSource("./docs")
            .WithOutput("./site")
            .WithTheme(TestPaths.DefaultTheme)
            .WithPdfExport("./book.pdf", pdfOnly: true)
            .Build();

        Assert.True(config.PdfExport.PdfOnly);
        Assert.False(config.PdfExport.ShouldGenerateSite);
        Assert.True(config.PdfExport.ShouldExport);
        Assert.Equal("./book.pdf", config.PdfExport.OutputFilePath);
    }
}
