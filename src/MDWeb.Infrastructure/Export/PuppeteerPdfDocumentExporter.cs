using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace MDWeb.Infrastructure.Export;

/// <summary>
/// Exports PDF by printing a bundled HTML document with Puppeteer (headless Chrome).
/// </summary>
public sealed class PuppeteerPdfDocumentExporter(
    IDocumentComposer composer,
    ILogger<PuppeteerPdfDocumentExporter> logger) : IDocumentExporter
{
    public string Format => "pdf";

    public async Task ExportAsync(
        DocumentExportRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var outputPath = Path.GetFullPath(request.OutputFilePath);
        var outputDirectory = Path.GetFullPath(request.HtmlOutputDirectory);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var document = composer.Compose(request.Context);
        var printHtml = PrintHtmlBuilder.Build(document);
        var printHtmlPath = Path.Combine(outputDirectory, PrintHtmlBuilder.PrintFileName);
        await File.WriteAllTextAsync(printHtmlPath, printHtml, cancellationToken);

        logger.LogInformation("Built print HTML with {SectionCount} sections", document.Sections.Count);

        var browserFetcher = new BrowserFetcher();
        await browserFetcher.DownloadAsync();

        await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true,
            Args = ["--no-sandbox", "--disable-setuid-sandbox", "--allow-file-access-from-files"]
        });

        await using var page = await browser.NewPageAsync();
        var fileUrl = new Uri(printHtmlPath).AbsoluteUri;

        logger.LogInformation("Printing {Url} to PDF", fileUrl);

        await page.GoToAsync(fileUrl, new NavigationOptions
        {
            WaitUntil = [WaitUntilNavigation.Networkidle0],
            Timeout = 120_000
        });

        await page.WaitForFunctionAsync(
            "() => window.__mdwebPrintReady === true",
            new WaitForFunctionOptions { Timeout = 120_000 });

        await page.PdfAsync(outputPath, new PdfOptions
        {
            PrintBackground = true,
            Format = PaperFormat.A4,
            MarginOptions = new MarginOptions
            {
                Top = "18mm",
                Bottom = "18mm",
                Left = "14mm",
                Right = "14mm"
            },
            DisplayHeaderFooter = true,
            HeaderTemplate = "<span></span>",
            FooterTemplate =
                "<div style=\"font-size:9px;width:100%;text-align:center;color:#64748b;padding-top:4mm\">" +
                "<span class=\"pageNumber\"></span> / <span class=\"totalPages\"></span></div>"
        });

        logger.LogInformation(
            "Wrote PDF ({SectionCount} sections) → {Path}",
            document.Sections.Count,
            outputPath);
    }
}
