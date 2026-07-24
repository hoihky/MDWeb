using MDWeb.Core.Models;
using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class LinkTargetIndexTests
{
    private static readonly MarkdownPage[] MafPages =
    [
        Page("index.html"),
        Page("1-foundations/01-introduction-to-ai-agents.html"),
        Page("1-foundations/02-the-dotnet-ai-stack.html"),
        Page("2-building-agents/01-setup-and-first-agent.html")
    ];

    [Fact]
    public void Resolve_ShortenedFolderName_MapsToNumberedFolder()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.Resolve("index.html", "foundations/01-introduction-to-ai-agents.html");

        Assert.Equal("1-foundations/01-introduction-to-ai-agents.html", resolved);
    }

    [Fact]
    public void Resolve_ExactPath_ReturnsRelativeFromCurrentPage()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.Resolve(
            "1-foundations/02-the-dotnet-ai-stack.html",
            "01-introduction-to-ai-agents.html");

        Assert.Equal("01-introduction-to-ai-agents.html", resolved);
    }

    [Fact]
    public void Resolve_ExternalUrl_ReturnsNull()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.Resolve("index.html", "https://learn.microsoft.com/docs");

        Assert.Null(resolved);
    }

    [Fact]
    public void Resolve_AnchorOnly_ReturnsNull()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.Resolve("index.html", "#section");

        Assert.Null(resolved);
    }

    [Fact]
    public void Resolve_MarkdownExtension_MapsToHtml()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.Resolve("index.html", "foundations/01-introduction-to-ai-agents.md");

        Assert.Equal("1-foundations/01-introduction-to-ai-agents.html", resolved);
    }

    [Fact]
    public void ResolveMarkdownRelative_HtmlLink_MapsToRelativeMd()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.ResolveMarkdownRelative(
            "index.md",
            "foundations/01-introduction-to-ai-agents.html");

        Assert.Equal("1-foundations/01-introduction-to-ai-agents.md", resolved);
    }

    [Fact]
    public void ResolveMarkdownRelative_FromNestedPage_UsesRelativePath()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.ResolveMarkdownRelative(
            "1-foundations/02-the-dotnet-ai-stack.md",
            "01-introduction-to-ai-agents.html");

        Assert.Equal("01-introduction-to-ai-agents.md", resolved);
    }

    [Fact]
    public void Resolve_WithFragment_PreservesAnchor()
    {
        var index = LinkTargetIndex.FromPages(MafPages);

        var resolved = index.Resolve("index.html", "foundations/01-introduction-to-ai-agents.html#overview");

        Assert.Equal("1-foundations/01-introduction-to-ai-agents.html#overview", resolved);
    }

    private static MarkdownPage Page(string outputPath) => new()
    {
        Name = Path.GetFileNameWithoutExtension(outputPath),
        RelativePath = outputPath.Replace(".html", ".md"),
        SourceFilePath = $"/tmp/{outputPath}",
        OutputRelativePath = outputPath
    };
}

public class InternalLinkRewriterTests
{
    [Fact]
    public void Rewrite_UpdatesAnchorHrefsInHtml()
    {
        var pages = new List<MarkdownPage>
        {
            new()
            {
                Name = "index",
                RelativePath = "index.md",
                SourceFilePath = "/tmp/index.md",
                OutputRelativePath = "index.html",
                HtmlContent = """
                    <p>Start <a href="foundations/01-introduction-to-ai-agents.html">here</a>.</p>
                    <p><a href="https://example.com">External</a></p>
                    """
            },
            new()
            {
                Name = "01-introduction-to-ai-agents",
                RelativePath = "1-foundations/01-introduction-to-ai-agents.md",
                SourceFilePath = "/tmp/1-foundations/01.md",
                OutputRelativePath = "1-foundations/01-introduction-to-ai-agents.html"
            }
        };

        var rewriter = new InternalLinkRewriter();
        var result = rewriter.Rewrite(pages[0].HtmlContent, pages[0].OutputRelativePath, pages);

        Assert.Contains("href=\"1-foundations/01-introduction-to-ai-agents.html\"", result);
        Assert.Contains("href=\"https://example.com\"", result);
        Assert.DoesNotContain("href=\"foundations/", result);
    }
}

public class MarkdownInternalLinkRewriterTests
{
    [Fact]
    public void Rewrite_ConvertsHtmlLinksToRelativeMarkdown()
    {
        var pages = new List<MarkdownPage>
        {
            new()
            {
                Name = "index",
                RelativePath = "index.md",
                SourceFilePath = "/tmp/index.md",
                OutputRelativePath = "index.html",
                RawMarkdown = "See [intro](foundations/01-introduction-to-ai-agents.html)."
            },
            new()
            {
                Name = "01-introduction-to-ai-agents",
                RelativePath = "1-foundations/01-introduction-to-ai-agents.md",
                SourceFilePath = "/tmp/1-foundations/01.md",
                OutputRelativePath = "1-foundations/01-introduction-to-ai-agents.html"
            }
        };

        var rewriter = new MarkdownInternalLinkRewriter();
        var result = rewriter.Rewrite(pages[0].RawMarkdown, pages[0].RelativePath, pages);

        Assert.Contains("[intro](1-foundations/01-introduction-to-ai-agents.md)", result);
        Assert.DoesNotContain(".html", result);
    }
}
