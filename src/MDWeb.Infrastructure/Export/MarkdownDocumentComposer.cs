using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Export;

/// <summary>
/// Composes markdown pages from the content tree into a single exportable document.
/// </summary>
public sealed class MarkdownDocumentComposer : IDocumentComposer
{
    public ComposedDocument Compose(SiteContext context)
    {
        var pages = new List<MarkdownPage>();
        CollectPages(context.Root, pages);

        var sections = new List<DocumentSection>();
        string? currentPart = null;

        foreach (var page in pages)
        {
            var partName = ExtractPartName(page.RelativePath);
            sections.Add(new DocumentSection
            {
                Title = page.Title ?? page.Name,
                HtmlContent = page.HtmlContent,
                PartName = partName != currentPart ? partName : null
            });
            currentPart = partName;
        }

        return new ComposedDocument
        {
            Title = context.Configuration.SiteTitle,
            Description = context.Configuration.SiteDescription,
            Sections = sections
        };
    }

    private static string? ExtractPartName(string relativePath)
    {
        var directory = Path.GetDirectoryName(relativePath)?.Replace('\\', '/');
        if (string.IsNullOrEmpty(directory))
        {
            return null;
        }

        var segment = directory.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (segment is null)
        {
            return null;
        }

        return segment.Replace('-', ' ').Replace('_', ' ');
    }

    private static void CollectPages(ContentNode node, List<MarkdownPage> pages)
    {
        if (node is MarkdownPage page)
        {
            pages.Add(page);
            return;
        }

        foreach (var child in ((ContentFolder)node).Children)
        {
            CollectPages(child, pages);
        }
    }
}
