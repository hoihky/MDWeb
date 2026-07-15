using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step 3: load theme templates.
/// </summary>
public sealed class LoadThemeStep(ITemplateEngine templateEngine, ILogger<LoadThemeStep> logger) : IGenerationStep
{
    public string Name => "Load Theme";

    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        if (!SiteGenerationGuard.ShouldGenerateSite(context))
        {
            return;
        }

        await templateEngine.LoadThemeAsync(context.Configuration.ThemeDirectory, cancellationToken);
        logger.LogInformation("Loaded theme from {ThemeDir}", context.Configuration.ThemeDirectory);
    }
}
