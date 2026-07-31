using MDWeb.Core.Models;

namespace MDWeb.Application.Building;

/// <summary>
/// Resolves footer HTML using CLI overrides, then defaults.
/// </summary>
internal static class SiteFooterResolver
{
    public static string Resolve(string? cliFooterHtml, string? cliFooterFilePath)
    {
        if (!string.IsNullOrWhiteSpace(cliFooterHtml))
        {
            return cliFooterHtml;
        }

        if (!string.IsNullOrWhiteSpace(cliFooterFilePath))
        {
            var path = Path.GetFullPath(cliFooterFilePath);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Footer file not found: {path}");
            }

            return File.ReadAllText(path);
        }

        return SiteFooterDefaults.Html;
    }
}
