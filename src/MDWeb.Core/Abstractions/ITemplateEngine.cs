namespace MDWeb.Core.Abstractions;

/// <summary>
/// Strategy: renders HTML from Scriban/Razor templates.
/// </summary>
public interface ITemplateEngine
{
    Task<string> RenderAsync(string templateName, object model, CancellationToken cancellationToken = default);
    Task LoadThemeAsync(string themeDirectory, CancellationToken cancellationToken = default);
}
