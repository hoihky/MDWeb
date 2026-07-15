using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using Microsoft.Extensions.Logging;

namespace MDWeb.Application.Watching;

/// <summary>
/// Watches source and theme directories and rebuilds the site on file changes.
/// </summary>
public sealed class SiteWatchService(
    ISiteGenerator generator,
    ILogger<SiteWatchService> logger)
{
    private static readonly HashSet<string> WatchedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".md", ".markdown", ".scriban", ".css", ".js", ".html", ".json", ".svg", ".png", ".jpg", ".jpeg", ".gif", ".webp"
    };

    public async Task RunAsync(SiteConfiguration configuration, CancellationToken cancellationToken = default)
    {
        await RebuildAsync(configuration, cancellationToken, isInitial: true);

        using var debouncer = new Debouncer(TimeSpan.FromMilliseconds(350));
        using var sourceWatcher = CreateWatcher(configuration.SourceDirectory);
        using var themeWatcher = CreateWatcher(configuration.ThemeDirectory);

        void ScheduleRebuild(string path, string changeType)
        {
            if (!ShouldWatch(path))
            {
                return;
            }

            debouncer.Schedule(async () =>
            {
                logger.LogInformation("Detected {ChangeType}: {Path}", changeType, path);
                await RebuildAsync(configuration, cancellationToken);
            });
        }

        sourceWatcher.Changed += (_, e) => ScheduleRebuild(e.FullPath, "change");
        sourceWatcher.Created += (_, e) => ScheduleRebuild(e.FullPath, "create");
        sourceWatcher.Deleted += (_, e) => ScheduleRebuild(e.FullPath, "delete");
        sourceWatcher.Renamed += (_, e) => ScheduleRebuild(e.FullPath, "rename");

        themeWatcher.Changed += (_, e) => ScheduleRebuild(e.FullPath, "change");
        themeWatcher.Created += (_, e) => ScheduleRebuild(e.FullPath, "create");
        themeWatcher.Deleted += (_, e) => ScheduleRebuild(e.FullPath, "delete");
        themeWatcher.Renamed += (_, e) => ScheduleRebuild(e.FullPath, "rename");

        sourceWatcher.EnableRaisingEvents = true;
        themeWatcher.EnableRaisingEvents = true;

        Console.WriteLine();
        Console.WriteLine("Watching for changes. Press Ctrl+C to stop.");
        Console.WriteLine($"  Source: {configuration.SourceDirectory}");
        Console.WriteLine($"  Theme:  {configuration.ThemeDirectory}");
        Console.WriteLine();

        try
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // Ctrl+C or cancellation
        }
    }

    private async Task RebuildAsync(SiteConfiguration configuration, CancellationToken cancellationToken, bool isInitial = false)
    {
        var label = isInitial ? "Initial build" : "Rebuilding";
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {label}...");

        var result = await generator.GenerateAsync(configuration, cancellationToken);

        if (result.Success)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] ✓ {result.PagesGenerated} pages ({result.Duration.TotalSeconds:F2}s)");
        }
        else
        {
            Console.Error.WriteLine($"[{DateTime.Now:HH:mm:ss}] ✗ Build failed:");
            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine($"  - {error}");
            }
        }
    }

    private static FileSystemWatcher CreateWatcher(string path) =>
        new(path)
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime
        };

    private static bool ShouldWatch(string path)
    {
        var fileName = Path.GetFileName(path);
        if (string.IsNullOrEmpty(fileName) || fileName.StartsWith('.'))
        {
            return false;
        }

        if (path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
            path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
            path.Contains($"{Path.DirectorySeparatorChar}output{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var extension = Path.GetExtension(path);
        return string.IsNullOrEmpty(extension) || WatchedExtensions.Contains(extension);
    }

    private sealed class Debouncer(TimeSpan delay) : IDisposable
    {
        private readonly object _lock = new();
        private CancellationTokenSource? _pending;

        public void Schedule(Func<Task> action)
        {
            lock (_lock)
            {
                _pending?.Cancel();
                _pending?.Dispose();
                _pending = new CancellationTokenSource();
                var token = _pending.Token;

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(delay, token);
                        await action();
                    }
                    catch (OperationCanceledException)
                    {
                        // superseded by a newer change
                    }
                }, CancellationToken.None);
            }
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _pending?.Cancel();
                _pending?.Dispose();
                _pending = null;
            }
        }
    }
}
