using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Chain of Responsibility: a single step in the site generation pipeline.
/// </summary>
public interface IGenerationStep
{
    string Name { get; }
    Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default);
}
