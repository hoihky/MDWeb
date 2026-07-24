using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step: normalize internal markdown links to working relative <c>.md</c> paths.
/// </summary>
public sealed class NormalizeMarkdownLinksStep(
    IMarkdownLinkRewriter markdownLinkRewriter,
    ILogger<NormalizeMarkdownLinksStep> logger) : IGenerationStep
{
    public string Name => "Normalize Markdown Links";

    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        var persist = context.Configuration.FixMarkdownLinksOnDisk;
        var changedFiles = 0;

        foreach (var page in context.AllPages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var original = page.RawMarkdown;
            var normalized = markdownLinkRewriter.Rewrite(
                original,
                page.RelativePath,
                context.AllPages);

            if (normalized.Equals(original, StringComparison.Ordinal))
            {
                continue;
            }

            page.RawMarkdown = normalized;
            changedFiles++;

            if (persist)
            {
                await File.WriteAllTextAsync(page.SourceFilePath, normalized, cancellationToken);
            }
        }

        if (changedFiles > 0)
        {
            logger.LogInformation(
                "Normalized internal links in {Count} markdown file(s){Persist}",
                changedFiles,
                persist ? " (written to disk)" : string.Empty);
        }
    }
}
