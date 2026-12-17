using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Parsing;
using Microsoft.Extensions.Logging;

namespace MDWeb.Infrastructure.Content;

/// <summary>
/// Reads markdown files from disk and builds a composite content tree.
/// </summary>
public sealed class FileSystemContentReader(ILogger<FileSystemContentReader> logger) : IContentReader
{
    public Task<ContentFolder> ReadAsync(SiteConfiguration configuration, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!Directory.Exists(configuration.SourceDirectory))
        {
            throw new DirectoryNotFoundException($"Source directory not found: {configuration.SourceDirectory}");
        }

        var root = new ContentFolder
        {
            Name = Path.GetFileName(configuration.SourceDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)),
            RelativePath = string.Empty,
            Title = configuration.SiteTitle
        };

        ReadDirectory(configuration.SourceDirectory, configuration.SourceDirectory, root, configuration.ExcludePatterns, cancellationToken);

        SortChildren(root);
        logger.LogInformation("Read content tree from {Source} with {Count} top-level items", configuration.SourceDirectory, root.Children.Count);

        return Task.FromResult(root);
    }

    private void ReadDirectory(
        string sourceRoot,
        string currentPath,
        ContentFolder folder,
        IReadOnlyList<string> excludePatterns,
        CancellationToken cancellationToken)
    {
        foreach (var subDir in Directory.GetDirectories(currentPath).OrderBy(Path.GetFileName, NaturalStringComparer.OrdinalIgnoreCase))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var dirName = Path.GetFileName(subDir);
            if (ShouldExclude(dirName, excludePatterns))
            {
                continue;
            }

            var childFolder = new ContentFolder
            {
                Name = dirName,
                RelativePath = Path.GetRelativePath(sourceRoot, subDir).Replace('\\', '/'),
                Title = FormatTitle(dirName)
            };

            ReadDirectory(sourceRoot, subDir, childFolder, excludePatterns, cancellationToken);
            ApplyIndexTitle(childFolder);
            folder.Children.Add(childFolder);
        }

        foreach (var file in Directory.GetFiles(currentPath, "*.md").OrderBy(Path.GetFileNameWithoutExtension, NaturalStringComparer.OrdinalIgnoreCase))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var fileName = Path.GetFileNameWithoutExtension(file);
            var relativePath = Path.GetRelativePath(sourceRoot, file).Replace('\\', '/');

            var page = new MarkdownPage
            {
                Name = fileName,
                RelativePath = relativePath,
                Title = FormatTitle(fileName),
                SourceFilePath = file,
                RawMarkdown = File.ReadAllText(file),
                OutputRelativePath = Path.ChangeExtension(relativePath, ".html")!.Replace('\\', '/')
            };

            FrontMatterParser.ApplyToPage(page);
            folder.Children.Add(page);
        }
    }

    private static void SortChildren(ContentFolder folder)
    {
        folder.Children.Sort((a, b) =>
        {
            var indexCompare = IsHomeCandidate(b).CompareTo(IsHomeCandidate(a));
            if (indexCompare != 0) return indexCompare;

            var orderCompare = a.Order.CompareTo(b.Order);
            return orderCompare != 0
                ? orderCompare
                : NaturalStringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
        });

        foreach (var child in folder.Children.OfType<ContentFolder>())
        {
            SortChildren(child);
        }
    }

    /// <summary>
    /// A section folder takes its sidebar name from the index page title when
    /// that title was set in front matter. Filename-derived titles are left alone.
    /// </summary>
    private static void ApplyIndexTitle(ContentFolder folder)
    {
        foreach (var page in folder.Children.OfType<MarkdownPage>())
        {
            if (!page.Name.Equals("index", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (page.FrontMatter.TryGetValue("title", out var title) && !string.IsNullOrWhiteSpace(title))
            {
                folder.Title = title;
            }

            return;
        }
    }

    private static bool IsHomeCandidate(ContentNode node) =>
        node is MarkdownPage page &&
        (page.Name.Equals("index", StringComparison.OrdinalIgnoreCase) ||
         page.Name.Equals("readme", StringComparison.OrdinalIgnoreCase));

    private static bool ShouldExclude(string name, IReadOnlyList<string> patterns) =>
        patterns.Any(p => name.Equals(p, StringComparison.OrdinalIgnoreCase));

    private static string FormatTitle(string name) =>
        name.Replace('-', ' ').Replace('_', ' ');
}
