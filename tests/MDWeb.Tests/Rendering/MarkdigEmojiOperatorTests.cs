using Markdig;
using Markdig.Extensions.AutoIdentifiers;

namespace MDWeb.Tests.Rendering;

public class MarkdigEmojiOperatorTests
{
    [Fact]
    public void EmojiExtension_ConvertsLessThanEqualsOutsideCode()
    {
        var withEmoji = Markdown.ToHtml(
            "if (x <= y)",
            new MarkdownPipelineBuilder().UseEmojiAndSmiley().Build());

        var withoutEmoji = Markdown.ToHtml(
            "if (x <= y)",
            new MarkdownPipelineBuilder().Build());

        Assert.NotEqual(withoutEmoji, withEmoji);
        Assert.Contains("⇐", withEmoji);
    }

    [Fact]
    public void EmojiOnlyMapping_DoesNotConvertComparisonOperatorsInProse()
    {
        var pipeline = new MarkdownPipelineBuilder()
            .UseEmojiAndSmiley(Markdig.Extensions.Emoji.EmojiMapping.DefaultEmojisOnlyMapping)
            .Build();

        var html = Markdown.ToHtml("if (x <= y && a >= b && c != d)", pipeline);

        Assert.Contains("&lt;=", html);
        Assert.Contains("&gt;=", html);
        Assert.Contains("!=", html);
        Assert.DoesNotContain("⇐", html);
        Assert.DoesNotContain("≤", html);
    }

    [Fact]
    public void SitePipeline_FencedCodeBlock_DoesNotApplyEmojiReplacements()
    {
        var pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseDiagrams()
            .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
            .UsePipeTables()
            .UseGridTables()
            .UseTaskLists()
            .UseEmojiAndSmiley()
            .UseBootstrap()
            .Build();

        var html = Markdown.ToHtml("""
            ```csharp
            if (x <= y && a >= b && c != d) {}
            ```
            """, pipeline);

        Assert.Contains("&lt;=", html);
        Assert.Contains("&gt;=", html);
        Assert.Contains("!=", html);
        Assert.DoesNotContain("⇐", html);
        Assert.DoesNotContain("≤", html);
        Assert.DoesNotContain("≥", html);
        Assert.DoesNotContain("≠", html);
    }
}
