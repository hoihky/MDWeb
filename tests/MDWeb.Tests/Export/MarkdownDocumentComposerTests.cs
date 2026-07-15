using MDWeb.Core.Models;
using MDWeb.Infrastructure.Export;

namespace MDWeb.Tests.Export;

public class MarkdownDocumentComposerTests
{
    [Fact]
    public void Compose_OrdersPagesByContentTree()
    {
        var root = new ContentFolder { Name = "root", RelativePath = string.Empty };
        var part = new ContentFolder { Name = "part01", RelativePath = "part01" };
        part.Children.Add(new MarkdownPage
        {
            Name = "01-a",
            RelativePath = "part01/01-a.md",
            SourceFilePath = "/tmp/01-a.md",
            Title = "Chapter A",
            HtmlContent = "<p>A</p>"
        });
        root.Children.Add(new MarkdownPage
        {
            Name = "index",
            RelativePath = "index.md",
            SourceFilePath = "/tmp/index.md",
            Title = "Home",
            HtmlContent = "<p>Home</p>"
        });
        root.Children.Add(part);

        var context = new SiteContext
        {
            Configuration = new SiteConfiguration
            {
                SourceDirectory = "/tmp",
                OutputDirectory = "/tmp/out",
                ThemeDirectory = TestPaths.DefaultTheme,
                SiteTitle = "Book",
                SiteDescription = "Desc"
            },
            Root = root
        };

        var composer = new MarkdownDocumentComposer();
        var document = composer.Compose(context);

        Assert.Equal("Book", document.Title);
        Assert.Equal(2, document.Sections.Count);
        Assert.Equal("Home", document.Sections[0].Title);
        Assert.Equal("Chapter A", document.Sections[1].Title);
        Assert.Equal("part01", document.Sections[1].PartName);
    }
}
