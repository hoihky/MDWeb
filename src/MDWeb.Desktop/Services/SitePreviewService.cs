using MDWeb.Desktop.Services.Abstractions;

namespace MDWeb.Desktop.Services;

public sealed class SitePreviewService(ILocalPreviewServer previewServer) : ISitePreviewService
{
    public async Task<string?> StartPreviewAsync(string outputDirectory, CancellationToken cancellationToken = default)
    {
        if (!Directory.Exists(outputDirectory))
        {
            return null;
        }

        await previewServer.StartAsync(outputDirectory, cancellationToken);

        var entry = ResolveEntryPage(outputDirectory);
        return entry is null ? null : $"{previewServer.BaseUrl}{entry}";
    }

    public void StopPreview() => previewServer.Stop();

    private static string? ResolveEntryPage(string outputDirectory)
    {
        var indexPath = Path.Combine(outputDirectory, "index.html");
        if (File.Exists(indexPath))
        {
            return "index.html";
        }

        var firstHtml = Directory
            .EnumerateFiles(outputDirectory, "*.html", SearchOption.AllDirectories)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .Select(path => Path.GetRelativePath(outputDirectory, path).Replace('\\', '/'))
            .FirstOrDefault();

        return firstHtml;
    }
}
