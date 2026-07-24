using MDWeb.Application.Building;
using MDWeb.Application.Generation;
using MDWeb.Application.Pipeline;
using MDWeb.Application.Watching;
using MDWeb.Core.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace MDWeb.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddMDWebApplication(this IServiceCollection services)
    {
        services.AddSingleton<ISiteBuilder, SiteBuilder>();
        services.AddSingleton<ISiteGenerator, SiteGenerator>();
        services.AddSingleton<SiteWatchService>();
        services.AddSingleton<SiteGenerationPipeline>();

        services.AddSingleton<IGenerationStep, ReadContentStep>();
        services.AddSingleton<IGenerationStep, NormalizeMarkdownLinksStep>();
        services.AddSingleton<IGenerationStep, RenderMarkdownStep>();
        services.AddSingleton<IGenerationStep, RewriteLinksStep>();
        services.AddSingleton<IGenerationStep, PostProcessHtmlStep>();
        services.AddSingleton<IGenerationStep, LoadThemeStep>();
        services.AddSingleton<IGenerationStep, GeneratePagesStep>();
        services.AddSingleton<IGenerationStep, CopyAssetsStep>();
        services.AddSingleton<IGenerationStep, ExportPdfStep>();

        return services;
    }
}
