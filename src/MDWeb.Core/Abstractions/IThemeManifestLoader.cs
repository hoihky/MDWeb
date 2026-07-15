using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Loads optional <see cref="ThemeManifest"/> metadata from a theme directory.
/// </summary>
public interface IThemeManifestLoader
{
    ThemeManifest Load(string themeDirectory);
}
