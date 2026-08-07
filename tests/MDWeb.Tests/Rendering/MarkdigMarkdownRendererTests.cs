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
    public void Render_FencedCodeBlock_PreservesComparisonOperators()
    {
        var result = _renderer.Render("""
            ```csharp
            if (x <= y && a >= b && c != d)
            {
                return true;
            }
            ```
            """);

        Assert.Contains("x &lt;= y", result.Html);
        Assert.Contains("a &gt;= b", result.Html);
        Assert.Contains("c != d", result.Html);
        Assert.DoesNotContain("≤", result.Html);
        Assert.DoesNotContain("≥", result.Html);
        Assert.DoesNotContain("≠", result.Html);
    }

    [Fact]
    public void Render_FencedCodeBlock_PreservesComparisonOperators_EvenWithSmileyPatterns()
    {
        var result = _renderer.Render("""
            ```csharp
            if (x <= y && a >= b && c != d) {}
            var arrow = <=>;
            ```
            """);

        Assert.Contains("&lt;=", result.Html);
        Assert.Contains("&gt;=", result.Html);
        Assert.Contains("!=", result.Html);
        Assert.DoesNotContain("⇐", result.Html);
        Assert.DoesNotContain("≤", result.Html);
        Assert.DoesNotContain("≥", result.Html);
        Assert.DoesNotContain("≠", result.Html);
    }

    [Fact]
    public void Render_ProperlyIndentedCodeBlock_PreservesComparisonOperators()
    {
        var result = _renderer.Render("    if (x <= y && a >= b && c != d)\n");

        Assert.Contains("&lt;=", result.Html);
        Assert.Contains("&gt;=", result.Html);
        Assert.Contains("!=", result.Html);
        Assert.DoesNotContain("⇐", result.Html);
        Assert.DoesNotContain("≤", result.Html);
    }

    [Fact]
    public void Render_InlineCode_PreservesComparisonOperators()
    {
        var result = _renderer.Render("Use `x <= y`, `a >= b`, and `c != d` in expressions.");

        Assert.Contains("<code>x &lt;= y</code>", result.Html);
        Assert.Contains("<code>a &gt;= b</code>", result.Html);
        Assert.Contains("<code>c != d</code>", result.Html);
        Assert.DoesNotContain("≤", result.Html);
        Assert.DoesNotContain("≥", result.Html);
        Assert.DoesNotContain("≠", result.Html);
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
