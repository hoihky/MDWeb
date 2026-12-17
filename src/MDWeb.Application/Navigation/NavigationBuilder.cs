using MDWeb.Core.Models;

namespace MDWeb.Application.Navigation;

/// <summary>
/// Builds sidebar navigation from the content tree.
/// </summary>
public static class NavigationBuilder
{
    public static NavigationItem Build(ContentFolder root, string? activePagePath = null)
    {
        return BuildNode(root, activePagePath, isRoot: true);
    }

    private static NavigationItem BuildNode(ContentNode node, string? activePagePath, bool isRoot)
    {
        if (node is MarkdownPage page)
        {
            return new NavigationItem
            {
                Title = NavLabel(page),
                Url = page.OutputRelativePath,
                IsActive = string.Equals(page.OutputRelativePath, activePagePath, StringComparison.OrdinalIgnoreCase)
            };
        }

        var folder = (ContentFolder)node;
        var item = new NavigationItem
        {
            Title = folder.Title ?? folder.Name,
            Url = null
        };

        foreach (var child in folder.Children)
        {
            item.Children.Add(BuildNode(child, activePagePath, isRoot: false));
        }

        return item;
    }

    /// <summary>
    /// Sidebar label. Front matter <c>nav</c> overrides the page title so a
    /// section landing page can read “目录” while the folder still uses the full title.
    /// </summary>
    private static string NavLabel(MarkdownPage page)
    {
        if (page.FrontMatter.TryGetValue("nav", out var nav) && !string.IsNullOrWhiteSpace(nav))
        {
            return nav;
        }

        return page.Title ?? page.Name;
    }

    public static List<FlatNavItem> Flatten(NavigationItem root, int depth = 0)
    {
        var result = new List<FlatNavItem>();

        foreach (var child in root.Children)
        {
            FlattenNode(child, depth, result);
        }

        return result;
    }

    private static void FlattenNode(NavigationItem item, int depth, List<FlatNavItem> result)
    {
        result.Add(new FlatNavItem
        {
            Title = item.Title,
            Url = item.Url,
            Depth = depth,
            IsActive = item.IsActive,
            IsGroup = item.Url is null && item.Children.Count > 0
        });

        foreach (var child in item.Children)
        {
            FlattenNode(child, depth + 1, result);
        }
    }

    public static void CollectPages(ContentNode node, List<MarkdownPage> pages)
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
