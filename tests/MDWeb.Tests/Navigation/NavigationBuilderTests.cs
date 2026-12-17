using MDWeb.Application.Navigation;
using MDWeb.Core.Models;

namespace MDWeb.Tests.Navigation;

public class NavigationBuilderTests
{
    [Fact]
    public void Build_MarksActivePage()
    {
        var root = CreateSampleTree();
        var nav = NavigationBuilder.Build(root, "guides/page.html");

        var flat = NavigationBuilder.Flatten(nav);
        var active = flat.Single(i => i.IsActive);

        Assert.Equal("Guide Page", active.Title);
        Assert.Equal("guides/page.html", active.Url);
    }

    [Fact]
    public void Flatten_AssignsDepthForNestedItems()
    {
        var root = CreateSampleTree();
        var nav = NavigationBuilder.Build(root);
        var flat = NavigationBuilder.Flatten(nav);

        Assert.Contains(flat, i => i.Title == "guides" && i.Depth == 0 && i.IsGroup);
        Assert.Contains(flat, i => i.Title == "Guide Page" && i.Depth == 1);
    }

    [Fact]
    public void Build_UsesNavFrontMatterForSidebarLabel()
    {
        var page = new MarkdownPage
        {
            Name = "index",
            RelativePath = "part/index.md",
            SourceFilePath = "/tmp/part/index.md",
            Title = "第 1 部分：Vulkan 启动",
            OutputRelativePath = "part/index.html"
        };
        page.FrontMatter["nav"] = "目录";

        var root = new ContentFolder { Name = "root", RelativePath = string.Empty };
        root.Children.Add(page);

        var flat = NavigationBuilder.Flatten(NavigationBuilder.Build(root));

        Assert.Contains(flat, i => i.Title == "目录" && i.Url == "part/index.html");
    }

    [Fact]
    public void CollectPages_GathersAllMarkdownPages()
    {
        var root = CreateSampleTree();
        var pages = new List<MarkdownPage>();
        NavigationBuilder.CollectPages(root, pages);

        Assert.Equal(2, pages.Count);
        Assert.Contains(pages, p => p.Name == "index");
        Assert.Contains(pages, p => p.Name == "page");
    }

    private static ContentFolder CreateSampleTree()
    {
        var root = new ContentFolder { Name = "root", RelativePath = string.Empty };

        root.Children.Add(new MarkdownPage
        {
            Name = "index",
            RelativePath = "index.md",
            SourceFilePath = "/tmp/index.md",
            Title = "Home",
            OutputRelativePath = "index.html"
        });

        var guides = new ContentFolder { Name = "guides", RelativePath = "guides", Title = "guides" };
        guides.Children.Add(new MarkdownPage
        {
            Name = "page",
            RelativePath = "guides/page.md",
            SourceFilePath = "/tmp/guides/page.md",
            Title = "Guide Page",
            OutputRelativePath = "guides/page.html"
        });

        root.Children.Add(guides);
        return root;
    }
}
