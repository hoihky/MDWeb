using MDWeb.Infrastructure.Parsing;

namespace MDWeb.Tests.Parsing;

public class FrontMatterParserTests
{
    [Fact]
    public void Parse_WithoutFrontMatter_ReturnsFullBody()
    {
        const string markdown = "# Hello\n\nWorld";

        var (frontMatter, body) = FrontMatterParser.Parse(markdown);

        Assert.Empty(frontMatter);
        Assert.Equal(markdown, body);
    }

    [Fact]
    public void Parse_WithFrontMatter_ExtractsMetadataAndBody()
    {
        const string markdown = """
            ---
            title: My Page
            order: 3
            ---
            # Content
            """;

        var (frontMatter, body) = FrontMatterParser.Parse(markdown);

        Assert.Equal("My Page", frontMatter["title"]);
        Assert.Equal("3", frontMatter["order"]);
        Assert.StartsWith("# Content", body.Trim());
    }

    [Fact]
    public void ApplyToPage_SetsTitleAndOrder()
    {
        var page = new MDWeb.Core.Models.MarkdownPage
        {
            Name = "test",
            RelativePath = "test.md",
            SourceFilePath = "/tmp/test.md",
            RawMarkdown = """
                ---
                title: Custom Title
                order: 5
                ---
                Body
                """
        };

        FrontMatterParser.ApplyToPage(page);

        Assert.Equal("Custom Title", page.Title);
        Assert.Equal(5, page.Order);
        Assert.Equal("Body", page.RawMarkdown.Trim());
    }
}
