using MDWeb.Application.Pipeline;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Generation;

/// <summary>
/// Facade: coordinates the full site generation process.
/// </summary>
public sealed class SiteGenerator(
    SiteGenerationPipeline pipeline,
    IOutputWriter outputWriter,
    ILogger<SiteGenerator> logger) : ISiteGenerator
{
    public async Task<GenerationResult> GenerateAsync(SiteConfiguration configuration, CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var errors = new List<string>();

        try
        {
            outputWriter.SetOutputDirectory(configuration.OutputDirectory);
            if (configuration.PdfExport.ShouldGenerateSite || configuration.PdfExport.RequiresHtmlSite)
            {
                outputWriter.CleanOutputDirectory();
            }
            else
            {
                Directory.CreateDirectory(configuration.OutputDirectory);
            }

            var context = new SiteContext { Configuration = configuration };
            await pipeline.ExecuteAsync(context, cancellationToken);

            stopwatch.Stop();
            logger.LogInformation(
                "Site generated successfully: {Pages} pages in {Duration}ms → {Output}",
                context.AllPages.Count,
                stopwatch.ElapsedMilliseconds,
                configuration.OutputDirectory);

            return GenerationResult.Ok(
                configuration.OutputDirectory,
                context.AllPages.Count,
                stopwatch.Elapsed,
                context.PdfOutputPath);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            logger.LogError(ex, "Site generation failed");
            errors.Add(ex.Message);
            return GenerationResult.Fail(errors, stopwatch.Elapsed);
        }
    }
}
