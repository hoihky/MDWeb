using MDWeb.Application.Building;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Themes;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Tests.Building;

public class SiteBuilderTests
{
    private static readonly IThemeManifestLoader ManifestLoader =
        new FileSystemThemeManifestLoader(NullLogger<FileSystemThemeManifestLoader>.Instance);

    [Fact]
    public void Build_WithAllRequiredFields_ReturnsConfiguration()
    {
        var config = new SiteBuilder(ManifestLoader)
            .WithSource("./docs")
            .WithOutput("./site")
            .WithTheme(TestPaths.DefaultTheme)
            .WithTitle("API Docs")
            .WithDescription("My API")
            .Build();

        Assert.EndsWith("docs", config.SourceDirectory.TrimEnd(Path.DirectorySeparatorChar));
        Assert.EndsWith("site", config.OutputDirectory.TrimEnd(Path.DirectorySeparatorChar));
        Assert.Equal("API Docs", config.SiteTitle);
        Assert.Equal("My API", config.SiteDescription);
        Assert.Equal(PublishMode.Site, config.ThemeManifest.PublishMode);
    }

    [Fact]
    public void Build_WithoutSource_Throws()
    {
        var builder = new SiteBuilder(ManifestLoader)
            .WithOutput("./site")
            .WithTheme(TestPaths.DefaultTheme);

        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }
}
