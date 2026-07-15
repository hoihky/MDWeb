using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class MarkdigMarkdownRendererTests
{
    private readonly MarkdigMarkdownRenderer _renderer = new();

    [Fact]
    public void Render_ConvertsMarkdownToHtml()
    {
        var result = _renderer.Render("## Hello **world**");

        Assert.Contains("<h2", result.Html);
        Assert.Contains("Hello", result.Html);
        Assert.Contains("<strong>world</strong>", result.Html);
    }

    [Fact]
    public void Render_FencedCodeBlock_IncludesLanguageClass()
    {
        var result = _renderer.Render("""
            ```csharp
            var x = 1;
            ```
            """);

        Assert.Contains("language-csharp", result.Html);
        Assert.Contains("var x = 1;", result.Html);
    }

    [Fact]
    public void Render_ExtractsHeadingsForTableOfContents()
    {
        var result = _renderer.Render("""
            # Title
            ## Section One
            ### Subsection
            """);

        Assert.Equal(3, result.Headings.Count);
        Assert.Equal("Title", result.Headings[0].Text);
        Assert.Equal(1, result.Headings[0].Level);
        Assert.Equal("Section One", result.Headings[1].Text);
        Assert.Equal(2, result.Headings[1].Level);
    }
}
