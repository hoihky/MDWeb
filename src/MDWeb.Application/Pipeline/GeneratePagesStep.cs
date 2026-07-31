using MDWeb.Application.Navigation;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step 4: generate HTML pages from templates.
/// </summary>
public sealed class GeneratePagesStep(
    ITemplateEngine templateEngine,
    IOutputWriter outputWriter,
    ILogger<GeneratePagesStep> logger) : IGenerationStep
{
    public string Name => "Generate Pages";

    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        if (!SiteGenerationGuard.ShouldGenerateSite(context))
        {
            return;
        }

        var manifest = context.Configuration.ThemeManifest;
        var templateName = manifest.LayoutTemplate;

        foreach (var page in context.AllPages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var navigation = manifest.IncludeNavigation
                ? NavigationBuilder.Build(context.Root, page.OutputRelativePath)
                : new NavigationItem { Title = string.Empty };
            var flatNav = manifest.IncludeNavigation
                ? NavigationBuilder.Flatten(navigation)
                : (IReadOnlyList<FlatNavItem>)[];
            var depth = page.OutputRelativePath.Count(c => c == '/');
            var pathPrefix = depth == 0 ? string.Empty : string.Concat(Enumerable.Repeat("../", depth));
            var homePage = context.HomePage ?? page;

            var model = new PageViewModel
            {
                SiteTitle = context.Configuration.SiteTitle,
                SiteDescription = context.Configuration.SiteDescription,
                PageTitle = page.Title ?? page.Name,
                Content = page.HtmlContent,
                Navigation = navigation,
                FlatNavigation = flatNav,
                TableOfContents = manifest.IncludeTableOfContents ? page.TableOfContents : [],
                RelativePath = page.OutputRelativePath,
                IsHome = page == context.HomePage,
                AssetPrefix = pathPrefix,
                RelPrefix = pathPrefix,
                HomeUrl = $"{pathPrefix}{homePage.OutputRelativePath}",
                IncludePreviewWrapper = manifest.IncludePreviewWrapper,
                FooterHtml = context.Configuration.FooterHtml
            };

            var html = await templateEngine.RenderAsync(templateName, model, cancellationToken);
            await outputWriter.WriteTextAsync(page.OutputRelativePath, html, cancellationToken);
        }

        logger.LogInformation("Generated {PageCount} HTML pages", context.AllPages.Count);
    }
}

internal sealed class PageViewModel
{
    public required string SiteTitle { get; init; }
    public required string SiteDescription { get; init; }
    public required string PageTitle { get; init; }
    public required string Content { get; init; }
    public required NavigationItem Navigation { get; init; }
    public IReadOnlyList<FlatNavItem> FlatNavigation { get; init; } = [];
    public IReadOnlyList<HeadingInfo> TableOfContents { get; init; } = [];
    public required string RelativePath { get; init; }
    public bool IsHome { get; init; }
    public required string AssetPrefix { get; init; }
    public required string RelPrefix { get; init; }
    public required string HomeUrl { get; init; }
    public bool IncludePreviewWrapper { get; init; }
    public required string FooterHtml { get; init; }
}
