using MDWeb.Desktop.Models;

namespace MDWeb.Desktop.Services.Abstractions;

public interface IThemePathResolver
{
    string ResolveThemesRootDirectory();
    string ResolveDefaultThemeDirectory();
    IReadOnlyList<BundledTheme> GetBundledThemes();
}
