using System.Text.Json;
using System.Text.Json.Serialization;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Infrastructure.Themes;

/// <summary>
/// Reads optional <c>theme.json</c> from a theme directory.
/// </summary>
public sealed class FileSystemThemeManifestLoader(ILogger<FileSystemThemeManifestLoader> logger) : IThemeManifestLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public ThemeManifest Load(string themeDirectory)
    {
        var manifestPath = Path.Combine(themeDirectory, "theme.json");
        if (!File.Exists(manifestPath))
        {
            return ThemeManifest.SiteDefault;
        }

        try
        {
            var json = File.ReadAllText(manifestPath);
            var dto = JsonSerializer.Deserialize<ThemeManifestDto>(json, JsonOptions);
            if (dto is null)
            {
                return ThemeManifest.SiteDefault;
            }

            return dto.ToManifest();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to parse theme manifest at {Path}; using site defaults", manifestPath);
            return ThemeManifest.SiteDefault;
        }
    }

    private sealed class ThemeManifestDto
    {
        [JsonPropertyName("publishMode")]
        public string? Mode { get; init; }
        public string? LayoutTemplate { get; init; }
        public bool? CopyAssets { get; init; }
        public bool? IncludeNavigation { get; init; }
        public bool? IncludeTableOfContents { get; init; }
        public bool? IncludePreviewWrapper { get; init; }

        public ThemeManifest ToManifest()
        {
            var mode = Mode?.ToLowerInvariant() switch
            {
                "wechat" => PublishMode.WeChat,
                "site" => PublishMode.Site,
                _ => PublishMode.Site
            };

            return new ThemeManifest
            {
                PublishMode = mode,
                LayoutTemplate = string.IsNullOrWhiteSpace(LayoutTemplate) ? "layout" : LayoutTemplate,
                CopyAssets = CopyAssets ?? mode != PublishMode.WeChat,
                IncludeNavigation = IncludeNavigation ?? mode != PublishMode.WeChat,
                IncludeTableOfContents = IncludeTableOfContents ?? mode != PublishMode.WeChat,
                IncludePreviewWrapper = IncludePreviewWrapper ?? false
            };
        }
    }
}
