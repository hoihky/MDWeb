using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Strategy: exports a composed document to a specific file format (PDF, etc.).
/// </summary>
public interface IDocumentExporter
{
    string Format { get; }

    Task ExportAsync(
        DocumentExportRequest request,
        CancellationToken cancellationToken = default);
}
