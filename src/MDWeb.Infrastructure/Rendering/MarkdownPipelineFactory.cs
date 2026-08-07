using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Extensions.Emoji;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Shared Markdig pipeline configuration for MDWeb renderers.
/// </summary>
internal static class MarkdownPipelineFactory
{
    public static MarkdownPipeline CreateSitePipeline() =>
        new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseDiagrams()
            .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
            .UsePipeTables()
            .UseGridTables()
            .UseTaskLists()
            .UseEmojiAndSmiley(EmojiMapping.DefaultEmojisOnlyMapping)
            .UseBootstrap()
            .Build();

    public static MarkdownPipeline CreateWeChatPipeline() =>
        new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UsePipeTables()
            .UseGridTables()
            .UseTaskLists()
            .UseEmojiAndSmiley(EmojiMapping.DefaultEmojisOnlyMapping)
            .Build();
}
