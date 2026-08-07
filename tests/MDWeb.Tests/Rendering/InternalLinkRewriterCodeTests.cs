using MDWeb.Core.Models;
using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class InternalLinkRewriterCodeTests
{
    [Fact]
    public void Rewrite_PreservesComparisonOperatorsInCodeBlocks()
    {
        var html = """
            <pre><code class="language-csharp">if (x &lt;= y &amp;&amp; a &gt;= b &amp;&amp; c != d)
            {
            }</code></pre>
            <p>Use <code>x &lt;= y</code> in expressions.</p>
            """;

        var pages = new List<MarkdownPage>
        {
            new()
            {
                Name = "index",
                RelativePath = "index.md",
                SourceFilePath = "/tmp/index.md",
                OutputRelativePath = "index.html"
            }
        };

        var rewriter = new InternalLinkRewriter();
        var result = rewriter.Rewrite(html, "index.html", pages);

        Assert.Contains("x &lt;= y", result);
        Assert.Contains("a &gt;= b", result);
        Assert.Contains("c != d", result);
        Assert.DoesNotContain("≤", result);
        Assert.DoesNotContain("≥", result);
        Assert.DoesNotContain("≠", result);
    }
}
