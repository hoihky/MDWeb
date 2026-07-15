using MDWeb.Core.Abstractions;

namespace MDWeb.Infrastructure.Export;

/// <summary>
/// Factory: resolves document exporters registered in DI by format name.
/// </summary>
public sealed class DocumentExporterResolver(IEnumerable<IDocumentExporter> exporters) : IDocumentExporterResolver
{
    public IDocumentExporter Resolve(string format)
    {
        var exporter = exporters.FirstOrDefault(e =>
            e.Format.Equals(format, StringComparison.OrdinalIgnoreCase));

        return exporter ?? throw new NotSupportedException(
            $"No document exporter registered for format '{format}'.");
    }
}
