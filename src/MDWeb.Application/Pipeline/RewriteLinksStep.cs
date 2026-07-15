using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step: rewrite internal HTML links to match actual output paths.
/// </summary>
public sealed class RewriteLinksStep(ILinkRewriter linkRewriter, ILogger<RewriteLinksStep> logger) : IGenerationStep
{
    public string Name => "Rewrite Links";

    public Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        if (!SiteGenerationGuard.ShouldGenerateSite(context))
        {
            return Task.CompletedTask;
        }

        foreach (var page in context.AllPages)
        {
            cancellationToken.ThrowIfCancellationRequested();
            page.HtmlContent = linkRewriter.Rewrite(
                page.HtmlContent,
                page.OutputRelativePath,
                context.AllPages);
        }

        logger.LogInformation("Rewrote internal links in {PageCount} pages", context.AllPages.Count);
        return Task.CompletedTask;
    }
}
