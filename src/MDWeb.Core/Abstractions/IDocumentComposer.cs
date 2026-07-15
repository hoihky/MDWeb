using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Strategy: assembles markdown pages into a structured document for export.
/// </summary>
public interface IDocumentComposer
{
    ComposedDocument Compose(SiteContext context);
}
