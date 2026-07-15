namespace MDWeb.Core.Abstractions;

/// <summary>
/// Factory: resolves the appropriate document exporter by format name.
/// </summary>
public interface IDocumentExporterResolver
{
    IDocumentExporter Resolve(string format);
}
