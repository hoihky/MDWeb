using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step 2: convert markdown to HTML.
/// </summary>
public sealed class RenderMarkdownStep(IMarkdownRenderer markdownRenderer, ILogger<RenderMarkdownStep> logger) : IGenerationStep
{
    public string Name => "Render Markdown";

    public Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        foreach (var page in context.AllPages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var result = markdownRenderer.Render(page.RawMarkdown);
            page.HtmlContent = result.Html;
            page.TableOfContents = result.Headings;
        }

        logger.LogInformation("Rendered {PageCount} pages to HTML", context.AllPages.Count);
        return Task.CompletedTask;
    }
}
