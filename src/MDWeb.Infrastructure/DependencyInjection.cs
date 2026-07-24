using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Content;
using MDWeb.Infrastructure.Export;
using MDWeb.Infrastructure.Output;
using MDWeb.Infrastructure.Rendering;
using MDWeb.Infrastructure.Templating;
using MDWeb.Infrastructure.Themes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddMDWebInfrastructure(this IServiceCollection services, string themeDirectory)
    {
        services.AddSingleton<IThemeManifestLoader, FileSystemThemeManifestLoader>();
        services.AddSingleton<IContentReader, FileSystemContentReader>();
        services.AddSingleton<ILinkRewriter, InternalLinkRewriter>();
        services.AddSingleton<IMarkdownLinkRewriter, MarkdownInternalLinkRewriter>();
        services.AddSingleton<ITemplateEngine, ScribanTemplateEngine>();
        services.AddSingleton<IOutputWriter, FileSystemOutputWriter>();
        services.AddSingleton<IDocumentComposer, MarkdownDocumentComposer>();
        services.AddSingleton<IDocumentExporter, PuppeteerPdfDocumentExporter>();
        services.AddSingleton<IDocumentExporterResolver, DocumentExporterResolver>();

        services.AddSingleton<MarkdigMarkdownRenderer>();
        services.AddSingleton<WeChatMarkdownRenderer>();
        services.AddSingleton<PassThroughHtmlPostProcessor>();
        services.AddSingleton<WeChatHtmlPostProcessor>();
        services.AddSingleton<IHtmlPostProcessor, PassThroughHtmlPostProcessor>();
        services.AddSingleton<IHtmlPostProcessor, WeChatHtmlPostProcessor>();

        var manifestLoader = new FileSystemThemeManifestLoader(NullLogger<FileSystemThemeManifestLoader>.Instance);
        var manifest = manifestLoader.Load(themeDirectory);
        services.AddSingleton(manifest);

        services.AddSingleton<IMarkdownRenderer>(sp =>
            manifest.PublishMode == PublishMode.WeChat
                ? sp.GetRequiredService<WeChatMarkdownRenderer>()
                : sp.GetRequiredService<MarkdigMarkdownRenderer>());

        services.AddSingleton<IThemeProvider>(_ => new FileSystemThemeProvider(
            themeDirectory,
            _.GetRequiredService<ILogger<FileSystemThemeProvider>>()));

        return services;
    }
}
