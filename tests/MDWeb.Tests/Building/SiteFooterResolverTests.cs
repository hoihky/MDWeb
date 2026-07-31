using MDWeb.Application.Building;
using MDWeb.Core.Models;

namespace MDWeb.Tests.Building;

public class SiteFooterResolverTests
{
    [Fact]
    public void Resolve_WithoutOverrides_UsesDefaultFooter()
    {
        var footer = SiteFooterResolver.Resolve(cliFooterHtml: null, cliFooterFilePath: null);

        Assert.Equal(SiteFooterDefaults.Html, footer);
    }

    [Fact]
    public void Resolve_WithCliFooter_UsesCliValue()
    {
        var footer = SiteFooterResolver.Resolve(
            cliFooterHtml: "<p>From CLI</p>",
            cliFooterFilePath: null);

        Assert.Equal("<p>From CLI</p>", footer);
    }

    [Fact]
    public void Resolve_WithFooterFile_UsesFileContents()
    {
        var source = TestPaths.CreateTempDirectory("footer-file-source");
        var footerFile = Path.Combine(source, "footer.html");
        File.WriteAllText(footerFile, "<p>From file</p>");

        var footer = SiteFooterResolver.Resolve(
            cliFooterHtml: null,
            cliFooterFilePath: footerFile);

        Assert.Equal("<p>From file</p>", footer);
    }

    [Fact]
    public void Resolve_CliFooterTakesPriorityOverFooterFile()
    {
        var source = TestPaths.CreateTempDirectory("footer-priority-source");
        var footerFile = Path.Combine(source, "footer.html");
        File.WriteAllText(footerFile, "<p>From file</p>");

        var footer = SiteFooterResolver.Resolve(
            cliFooterHtml: "<p>From CLI</p>",
            cliFooterFilePath: footerFile);

        Assert.Equal("<p>From CLI</p>", footer);
    }

    [Fact]
    public void Resolve_WithMissingFooterFile_Throws()
    {
        var source = TestPaths.CreateTempDirectory("footer-missing-file");

        Assert.Throws<FileNotFoundException>(() =>
            SiteFooterResolver.Resolve(
                cliFooterHtml: null,
                cliFooterFilePath: Path.Combine(source, "missing.html")));
    }
}
