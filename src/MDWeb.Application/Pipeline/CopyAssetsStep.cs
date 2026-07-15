using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step 5: copy theme assets (CSS, JS, fonts).
/// </summary>
public sealed class CopyAssetsStep(IThemeProvider themeProvider, ILogger<CopyAssetsStep> logger) : IGenerationStep
{
    public string Name => "Copy Assets";

    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        if (!SiteGenerationGuard.ShouldGenerateSite(context))
        {
            return;
        }

        if (!context.Configuration.ThemeManifest.CopyAssets)
        {
            logger.LogInformation("Skipping theme assets (disabled by theme manifest)");
            return;
        }

        await themeProvider.CopyAssetsAsync(context.Configuration.OutputDirectory, cancellationToken);
        logger.LogInformation("Theme assets copied");
    }
}
