using MDWeb.Core.Models;

namespace MDWeb.Application.Pipeline;

/// <summary>
/// Guards pipeline steps that only apply to HTML site generation.
/// </summary>
internal static class SiteGenerationGuard
{
    public static bool ShouldGenerateSite(SiteContext context)
    {
        var pdf = context.Configuration.PdfExport;
        return pdf.ShouldGenerateSite || pdf.RequiresHtmlSite;
    }
}
