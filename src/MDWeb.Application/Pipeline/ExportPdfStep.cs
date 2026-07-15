using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Pipeline step: export composed markdown content to a single PDF file.
/// </summary>
public sealed class ExportPdfStep(
    IDocumentExporterResolver exporterResolver,
    ILogger<ExportPdfStep> logger) : IGenerationStep
{
    public string Name => "Export PDF";

    public async Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
    {
        var pdfOptions = context.Configuration.PdfExport;
        if (!pdfOptions.ShouldExport)
        {
            return;
        }

        var outputPath = pdfOptions.OutputFilePath
            ?? Path.Combine(context.Configuration.OutputDirectory, "document.pdf");
        outputPath = Path.GetFullPath(outputPath);

        var request = new DocumentExportRequest
        {
            Context = context,
            OutputFilePath = outputPath,
            HtmlOutputDirectory = context.Configuration.OutputDirectory
        };

        var exporter = exporterResolver.Resolve("pdf");
        await exporter.ExportAsync(request, cancellationToken);

        context.PdfOutputPath = outputPath;
        logger.LogInformation("Exported PDF to {Path}", outputPath);
    }
}
