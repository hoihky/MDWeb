using System.Text.RegularExpressions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Index of generated page paths for resolving internal links.
/// </summary>
internal sealed class LinkTargetIndex
{
    private static readonly Regex NumberedFolderPrefix = new(@"^\d+-", RegexOptions.Compiled);

    private readonly HashSet<string> _outputPaths;
    private readonly Dictionary<string, List<string>> _byFileName;

    private LinkTargetIndex(IEnumerable<string> outputPaths)
    {
        var paths = outputPaths.Select(NormalizePath).ToList();
        _outputPaths = new HashSet<string>(paths, StringComparer.OrdinalIgnoreCase);
        _byFileName = paths
            .GroupBy(p => Path.GetFileName(p)!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
    }

    public static LinkTargetIndex FromPages(IReadOnlyList<MarkdownPage> pages) =>
        new(pages.Select(p => p.OutputRelativePath));

    public string? Resolve(string currentPageOutputPath, string href)
    {
        if (!TrySplitHref(href, out var pathPart, out var fragment))
        {
            return null;
        }

        var resolvedFromCurrent = ResolveRelativeToPage(currentPageOutputPath, pathPart);
        resolvedFromCurrent = NormalizeHtmlExtension(resolvedFromCurrent);
        if (_outputPaths.Contains(resolvedFromCurrent))
        {
            return FormatHref(resolvedFromCurrent, currentPageOutputPath, fragment);
        }

        var target = FindFuzzyTarget(resolvedFromCurrent) ?? FindFuzzyTarget(NormalizeHtmlExtension(pathPart));
        if (target is null)
        {
            return null;
        }

        return FormatHref(target, currentPageOutputPath, fragment);
    }

    private string? FindFuzzyTarget(string path)
    {
        var normalized = NormalizePath(path);
        if (_outputPaths.Contains(normalized))
        {
            return normalized;
        }

        var fileName = Path.GetFileName(normalized);
        if (string.IsNullOrEmpty(fileName))
        {
            return null;
        }

        if (_byFileName.TryGetValue(fileName, out var sameName))
        {
            var suffixMatches = sameName
                .Where(p => PathEndsWithSegments(p, normalized))
                .ToList();

            if (suffixMatches.Count == 1)
            {
                return suffixMatches[0];
            }

            if (sameName.Count == 1)
            {
                return sameName[0];
            }
        }

        var fuzzyMatches = _outputPaths
            .Where(p => PathEndsWithFuzzySegments(p, normalized))
            .ToList();

        return fuzzyMatches.Count == 1 ? fuzzyMatches[0] : null;
    }

    private static bool PathEndsWithSegments(string outputPath, string linkPath)
    {
        var outputSegments = SplitPath(outputPath);
        var linkSegments = SplitPath(linkPath);

        if (linkSegments.Length > outputSegments.Length)
        {
            return false;
        }

        var offset = outputSegments.Length - linkSegments.Length;
        for (var i = 0; i < linkSegments.Length; i++)
        {
            if (!outputSegments[offset + i].Equals(linkSegments[i], StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    private static bool PathEndsWithFuzzySegments(string outputPath, string linkPath)
    {
        var outputSegments = SplitPath(outputPath);
        var linkSegments = SplitPath(linkPath);

        if (linkSegments.Length == 0 || outputSegments.Length == 0)
        {
            return false;
        }

        if (!outputSegments[^1].Equals(linkSegments[^1], StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (linkSegments.Length > outputSegments.Length)
        {
            return false;
        }

        var offset = outputSegments.Length - linkSegments.Length;
        for (var i = 0; i < linkSegments.Length - 1; i++)
        {
            if (!FolderMatches(linkSegments[i], outputSegments[offset + i]))
            {
                return false;
            }
        }

        return true;
    }

    private static bool FolderMatches(string linkFolder, string outputFolder) =>
        linkFolder.Equals(outputFolder, StringComparison.OrdinalIgnoreCase)
        || linkFolder.Equals(NumberedFolderPrefix.Replace(outputFolder, string.Empty), StringComparison.OrdinalIgnoreCase);

    private static string FormatHref(string targetPath, string currentPageOutputPath, string? fragment)
    {
        var relative = MakeRelativeUrl(currentPageOutputPath, targetPath);
        return string.IsNullOrEmpty(fragment) ? relative : $"{relative}#{fragment}";
    }

    private static string MakeRelativeUrl(string fromPagePath, string toPagePath)
    {
        var fromUri = new Uri($"file:///{NormalizePath(fromPagePath)}");
        var toUri = new Uri($"file:///{NormalizePath(toPagePath)}");
        return Uri.UnescapeDataString(fromUri.MakeRelativeUri(toUri).ToString());
    }

    private static string ResolveRelativeToPage(string currentPageOutputPath, string pathPart)
    {
        var currentDir = Path.GetDirectoryName(NormalizePath(currentPageOutputPath))?.Replace('\\', '/') ?? string.Empty;
        if (string.IsNullOrEmpty(currentDir))
        {
            return NormalizePath(pathPart);
        }

        var baseUri = new Uri($"file:///{currentDir}/");
        var resolved = new Uri(baseUri, pathPart);
        return NormalizePath(resolved.AbsolutePath.TrimStart('/'));
    }

    private static bool TrySplitHref(string href, out string pathPart, out string? fragment)
    {
        pathPart = href;
        fragment = null;

        if (string.IsNullOrWhiteSpace(href)
            || href.StartsWith('#')
            || href.Contains("://", StringComparison.Ordinal)
            || href.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase)
            || href.StartsWith("tel:", StringComparison.OrdinalIgnoreCase)
            || href.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var hashIndex = href.IndexOf('#');
        if (hashIndex >= 0)
        {
            fragment = href[(hashIndex + 1)..];
            pathPart = href[..hashIndex];
        }

        if (string.IsNullOrEmpty(pathPart))
        {
            return false;
        }

        return pathPart.EndsWith(".html", StringComparison.OrdinalIgnoreCase)
               || pathPart.EndsWith(".htm", StringComparison.OrdinalIgnoreCase)
               || pathPart.EndsWith(".md", StringComparison.OrdinalIgnoreCase);
    }

    private static string[] SplitPath(string path) =>
        NormalizePath(path).Split('/', StringSplitOptions.RemoveEmptyEntries);

    private static string NormalizePath(string path) =>
        path.Replace('\\', '/').TrimStart('/');

    private static string NormalizeHtmlExtension(string path) =>
        path.EndsWith(".md", StringComparison.OrdinalIgnoreCase)
            ? Path.ChangeExtension(path, ".html")!.Replace('\\', '/')
            : path;
}
