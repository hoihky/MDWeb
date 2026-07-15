namespace MDWeb.Core.Abstractions;

/// <summary>
/// Provides theme assets (templates, CSS, JS) for site generation.
/// </summary>
public interface IThemeProvider
{
    string ThemeDirectory { get; }
    Task CopyAssetsAsync(string outputDirectory, CancellationToken cancellationToken = default);
    IReadOnlyList<string> GetTemplateNames();
}
