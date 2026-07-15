using System.Text;
using System.Text.RegularExpressions;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Syntax;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Markdig-based markdown renderer with syntax highlighting and auto heading IDs.
/// </summary>
public sealed class MarkdigMarkdownRenderer : IMarkdownRenderer
{
    private readonly MarkdownPipeline _pipeline;

    public MarkdigMarkdownRenderer()
    {
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseDiagrams()
            .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
            .UsePipeTables()
            .UseGridTables()
            .UseTaskLists()
            .UseEmojiAndSmiley()
            .UseBootstrap()
            .Build();
    }

    public MarkdownRenderResult Render(string markdown)
    {
        var document = Markdown.Parse(markdown, _pipeline);
        var html = Markdown.ToHtml(document, _pipeline);
        html = CodeBlockIndentFixer.Fix(html);
        var headings = ExtractHeadings(document);

        return new MarkdownRenderResult
        {
            Html = html,
            Headings = headings
        };
    }

    private static List<HeadingInfo> ExtractHeadings(MarkdownDocument document)
    {
        var headings = new List<HeadingInfo>();

        foreach (var heading in document.Descendants<HeadingBlock>())
        {
            if (heading.Inline is null)
            {
                continue;
            }

            var text = GetInlineText(heading.Inline);
            if (string.IsNullOrWhiteSpace(text))
            {
                continue;
            }

            headings.Add(new HeadingInfo
            {
                Id = Slugify(text),
                Text = text,
                Level = heading.Level
            });
        }

        return headings;
    }

    private static string GetInlineText(Markdig.Syntax.Inlines.ContainerInline? inline)
    {
        if (inline is null)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        foreach (var literal in inline.Descendants<Markdig.Syntax.Inlines.LiteralInline>())
        {
            builder.Append(literal.Content.ToString());
        }

        return builder.ToString();
    }

    private static string Slugify(string text)
    {
        var slug = text.ToLowerInvariant();
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", string.Empty);
        slug = Regex.Replace(slug, @"\s+", "-");
        return slug.Trim('-');
    }
}
