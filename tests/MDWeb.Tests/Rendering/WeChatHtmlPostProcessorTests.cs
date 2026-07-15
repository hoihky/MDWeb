using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class WeChatHtmlPostProcessorTests
{
    private readonly WeChatHtmlPostProcessor _processor = new();

    [Fact]
    public void Process_StripsClassAndIdAttributes()
    {
        var html = """<p class="lead" id="intro">Hello</p>""";

        var result = _processor.Process(html);

        Assert.DoesNotContain("class=", result, StringComparison.Ordinal);
        Assert.DoesNotContain("id=", result, StringComparison.Ordinal);
        Assert.Contains("Hello", result);
        Assert.Contains("style=", result, StringComparison.Ordinal);
    }

    [Fact]
    public void Process_AppliesInlineStylesToHeadings()
    {
        var html = "<h2>Section</h2>";

        var result = _processor.Process(html);

        Assert.Contains("<h2", result);
        Assert.Contains("font-size: 20px", result);
        Assert.Contains("Section", result);
    }

    [Fact]
    public void Process_RemovesScriptTags()
    {
        var html = """<p>Text</p><script>alert(1)</script>""";

        var result = _processor.Process(html);

        Assert.DoesNotContain("script", result, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Text", result);
    }

    [Fact]
    public void Process_ReplacesMermaidWithPlaceholder()
    {
        var html = """<pre><code class="language-mermaid">graph TD; A-->B;</code></pre>""";

        var result = _processor.Process(html);

        Assert.DoesNotContain("mermaid", result, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Diagram", result);
    }

    [Fact]
    public void Process_StylesCodeBlocks()
    {
        var html = """<pre><code>const x = 1;</code></pre>""";

        var result = _processor.Process(html);

        Assert.Contains("background-color: #282c34", result);
        Assert.Contains("const x = 1;", result);
    }
}
