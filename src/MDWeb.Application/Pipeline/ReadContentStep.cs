using MDWeb.Application.Navigation;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step 1: read markdown files and build content tree.
/// </summary>
public sealed class ReadContentStep(IContentReader contentReader, ILogger<ReadContentStep> logger) : IGenerationStep
{
    public string Name => "Read Content";

    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        context.Root = await contentReader.ReadAsync(context.Configuration, cancellationToken);
        NavigationBuilder.CollectPages(context.Root, context.AllPages);

        context.HomePage = context.AllPages.FirstOrDefault(p =>
            p.Name.Equals("index", StringComparison.OrdinalIgnoreCase) ||
            p.Name.Equals("readme", StringComparison.OrdinalIgnoreCase))
            ?? context.AllPages.FirstOrDefault();

        logger.LogInformation("Loaded {PageCount} markdown pages", context.AllPages.Count);
    }
}
