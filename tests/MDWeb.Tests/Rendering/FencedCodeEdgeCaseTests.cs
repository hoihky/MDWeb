using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class FencedCodeEdgeCaseTests
{
    private readonly MarkdigMarkdownRenderer _renderer = new();

    [Theory]
    [InlineData("```csharp\nif (x <= y) {}\n```")]
    [InlineData(" ```csharp\nif (x <= y) {}\n```")]
    [InlineData("```\nif (x <= y) {}\n```")]
    [InlineData("~~~csharp\nif (x <= y) {}\n~~~")]
    [InlineData("````csharp\nif (x <= y) {}\n````")]
    public void FencedVariants_PreserveComparisonOperators(string markdown)
    {
        var result = _renderer.Render(markdown);

        Assert.DoesNotContain("⇐", result.Html);
        Assert.DoesNotContain("≤", result.Html);
        Assert.DoesNotContain("≥", result.Html);
        Assert.DoesNotContain("≠", result.Html);
        Assert.Contains("&lt;=", result.Html);
    }
}
