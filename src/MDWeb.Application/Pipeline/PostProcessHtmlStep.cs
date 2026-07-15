using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step: apply publish-profile HTML transforms after markdown rendering.
/// </summary>
public sealed class PostProcessHtmlStep(
    IEnumerable<IHtmlPostProcessor> postProcessors,
    ILogger<PostProcessHtmlStep> logger) : IGenerationStep
{
    public string Name => "Post-Process HTML";

    public Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        if (!SiteGenerationGuard.ShouldGenerateSite(context))
        {
            return Task.CompletedTask;
        }

        var mode = context.Configuration.ThemeManifest.PublishMode;
        var processor = postProcessors.FirstOrDefault(p => p.Mode == mode);
        if (processor is null || mode == PublishMode.Site)
        {
            return Task.CompletedTask;
        }

        foreach (var page in context.AllPages)
        {
            cancellationToken.ThrowIfCancellationRequested();
            page.HtmlContent = processor.Process(page.HtmlContent);
        }

        logger.LogInformation("Post-processed {PageCount} pages for {Mode}", context.AllPages.Count, mode);
        return Task.CompletedTask;
    }
}
