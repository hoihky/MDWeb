using MDWeb.Application;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Desktop.Models;
using MDWeb.Desktop.Services.Abstractions;
using MDWeb.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MDWeb.Desktop.Services;

public sealed class SiteGenerationService : ISiteGenerationService
{
    public async Task<GenerationResult> GenerateAsync(
        SiteGenerationRequest request,
        CancellationToken cancellationToken = default)
    {
        using var host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddMDWebApplication();
                services.AddMDWebInfrastructure(request.ThemeDirectory);
            })
            .Build();

        var builder = host.Services.GetRequiredService<ISiteBuilder>();
        var siteBuilder = builder
            .WithSource(request.SourceDirectory)
            .WithOutput(request.OutputDirectory)
            .WithTheme(request.ThemeDirectory)
            .WithTitle(request.SiteTitle)
            .WithDescription(request.Description ?? "Generated documentation site");

        if (!string.IsNullOrWhiteSpace(request.FooterHtml))
        {
            siteBuilder = siteBuilder.WithFooter(request.FooterHtml);
        }
        else if (!string.IsNullOrWhiteSpace(request.FooterFilePath))
        {
            siteBuilder = siteBuilder.WithFooterFile(request.FooterFilePath);
        }

        var configuration = siteBuilder.Build();

        var generator = host.Services.GetRequiredService<ISiteGenerator>();
        return await generator.GenerateAsync(configuration, cancellationToken);
    }
}
