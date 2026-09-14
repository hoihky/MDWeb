using MDWeb.Core.Models;
using MDWeb.Desktop.Models;

namespace MDWeb.Desktop.Services.Abstractions;

public interface ISiteGenerationService
{
    Task<GenerationResult> GenerateAsync(
        SiteGenerationRequest request,
        CancellationToken cancellationToken = default);
}
