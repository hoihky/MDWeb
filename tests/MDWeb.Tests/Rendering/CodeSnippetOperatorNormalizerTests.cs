using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class CodeSnippetOperatorNormalizerTests
{
    [Fact]
    public void Normalize_PreCode_ReplacesUnicodeComparisonOperators()
    {
        var html = """
            <pre><code class="language-csharp">if (x ≤ y &amp;&amp; a ≥ b &amp;&amp; c ≠ d)
            {
            }</code></pre>
            """;

        var result = CodeSnippetOperatorNormalizer.Normalize(html);

        Assert.Contains("x &lt;= y", result);
        Assert.Contains("a &gt;= b", result);
        Assert.Contains("c != d", result);
        Assert.DoesNotContain("≤", result);
        Assert.DoesNotContain("≥", result);
        Assert.DoesNotContain("≠", result);
    }

    [Fact]
    public void Normalize_InlineCode_ReplacesUnicodeComparisonOperators()
    {
        var html = """<p>Use <code>x ≤ y</code> in expressions.</p>""";

        var result = CodeSnippetOperatorNormalizer.Normalize(html);

        Assert.Contains("<code>x &lt;= y</code>", result);
        Assert.DoesNotContain("≤", result);
    }

    [Fact]
    public void Normalize_ReplacesSmileyArrowInCode()
    {
        var html = """<pre><code>if (x ⇐ y) {}</code></pre>""";

        var result = CodeSnippetOperatorNormalizer.Normalize(html);

        Assert.Contains("x &lt;= y", result);
        Assert.DoesNotContain("⇐", result);
    }
}
