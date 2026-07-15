namespace MDWeb.Core.Models;

/// <summary>
/// Request to export a generated HTML site to a document file (PDF).
/// </summary>
public sealed class DocumentExportRequest
{
    public required SiteContext Context { get; init; }
    public required string OutputFilePath { get; init; }
    public required string HtmlOutputDirectory { get; init; }
}
