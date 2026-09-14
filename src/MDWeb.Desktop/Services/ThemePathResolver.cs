using System.Text.Json;
using MDWeb.Desktop.Models;
using MDWeb.Desktop.Services.Abstractions;

namespace MDWeb.Desktop.Services;

public sealed class ThemePathResolver : IThemePathResolver
{
    public string ResolveThemesRootDirectory()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "themes"),
            Path.Combine(Directory.GetCurrentDirectory(), "themes"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "themes")),
        };

        return candidates.FirstOrDefault(Directory.Exists)
            ?? Path.Combine(AppContext.BaseDirectory, "themes");
    }

    public string ResolveDefaultThemeDirectory()
    {
        var defaultTheme = Path.Combine(ResolveThemesRootDirectory(), "default");
        return Directory.Exists(defaultTheme)
            ? defaultTheme
            : Path.Combine(AppContext.BaseDirectory, "themes", "default");
    }

    public IReadOnlyList<BundledTheme> GetBundledThemes()
    {
        var themesRoot = ResolveThemesRootDirectory();
        if (!Directory.Exists(themesRoot))
        {
            return [];
        }

        return Directory.EnumerateDirectories(themesRoot)
            .Select(CreateBundledTheme)
            .OrderBy(theme => theme.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static BundledTheme CreateBundledTheme(string directoryPath)
    {
        var id = Path.GetFileName(directoryPath);
        var displayName = FormatThemeName(id);
        var themeJsonPath = Path.Combine(directoryPath, "theme.json");

        if (File.Exists(themeJsonPath))
        {
            try
            {
                using var stream = File.OpenRead(themeJsonPath);
                using var document = JsonDocument.Parse(stream);
                if (document.RootElement.TryGetProperty("name", out var nameElement)
                    && nameElement.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(nameElement.GetString()))
                {
                    displayName = nameElement.GetString()!;
                }
                else if (document.RootElement.TryGetProperty("publishMode", out var modeElement)
                         && modeElement.ValueKind == JsonValueKind.String
                         && !string.IsNullOrWhiteSpace(modeElement.GetString()))
                {
                    displayName = FormatThemeName(modeElement.GetString()!);
                }
            }
            catch
            {
                // Fall back to folder name when theme.json cannot be read.
            }
        }

        return new BundledTheme
        {
            Id = id,
            Name = displayName,
            DirectoryPath = directoryPath,
        };
    }

    private static string FormatThemeName(string value) =>
        string.Concat(value.Select((character, index) =>
            index == 0 ? char.ToUpperInvariant(character) : character));
}
