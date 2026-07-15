using MDWeb.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MDWeb.Infrastructure.Themes;

public sealed class FileSystemThemeProvider(string themeDirectory, ILogger<FileSystemThemeProvider> logger) : IThemeProvider
{
    public string ThemeDirectory => themeDirectory;

    public IReadOnlyList<string> GetTemplateNames()
    {
        var templatesDir = Path.Combine(themeDirectory, "templates");
        if (!Directory.Exists(templatesDir))
        {
            return [];
        }

        return Directory.GetFiles(templatesDir, "*.scriban")
            .Select(f => Path.GetFileNameWithoutExtension(f)!)
            .ToList();
    }

    public async Task CopyAssetsAsync(string outputDirectory, CancellationToken cancellationToken = default)
    {
        var assetsDir = Path.Combine(themeDirectory, "assets");
        if (!Directory.Exists(assetsDir))
        {
            logger.LogWarning("No assets directory found at {AssetsDir}", assetsDir);
            return;
        }

        var outputAssets = Path.Combine(outputDirectory, "assets");
        Directory.CreateDirectory(outputAssets);

        foreach (var file in Directory.GetFiles(assetsDir, "*", SearchOption.AllDirectories))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var relative = Path.GetRelativePath(assetsDir, file);
            var dest = Path.Combine(outputAssets, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
            await using var source = File.OpenRead(file);
            await using var destStream = File.Create(dest);
            await source.CopyToAsync(destStream, cancellationToken);
        }

        logger.LogInformation("Copied theme assets to {Output}", outputAssets);
    }
}
