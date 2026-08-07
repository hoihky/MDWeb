using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class RawHtmlCodeTests
{
    private readonly MarkdigMarkdownRenderer _renderer = new();

    [Fact]
    public void RawHtmlPreCode_PreservesComparisonOperators()
    {
        var result = _renderer.Render("""
            <pre><code class="language-csharp">if (x <= y && a >= b && c != d) {}</code></pre>
            """);

        Assert.Contains("<=", result.Html);
        Assert.Contains(">=", result.Html);
        Assert.Contains("!=", result.Html);
        Assert.DoesNotContain("⇐", result.Html);
        Assert.DoesNotContain("≤", result.Html);
    }
}
