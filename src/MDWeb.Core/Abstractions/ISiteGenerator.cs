using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

public interface ISiteGenerator
{
    Task<GenerationResult> GenerateAsync(SiteConfiguration configuration, CancellationToken cancellationToken = default);
}
