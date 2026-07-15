using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Chain of Responsibility: orchestrates all generation steps in order.
/// </summary>
public sealed class SiteGenerationPipeline(
    IEnumerable<IGenerationStep> steps,
    ILogger<SiteGenerationPipeline> logger)
{
    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        foreach (var step in steps)
        {
            logger.LogInformation("Running step: {StepName}", step.Name);
            await step.ExecuteAsync(context, cancellationToken);
        }
    }
}
