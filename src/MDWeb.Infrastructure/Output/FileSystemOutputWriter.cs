using MDWeb.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace MDWeb.Infrastructure.Output;

public sealed class FileSystemOutputWriter : IOutputWriter
{
    private readonly ILogger<FileSystemOutputWriter> _logger;
    private string _outputDirectory = string.Empty;

    public FileSystemOutputWriter(ILogger<FileSystemOutputWriter> logger)
    {
        _logger = logger;
    }

    public void SetOutputDirectory(string outputDirectory)
    {
        _outputDirectory = Path.GetFullPath(outputDirectory);
    }

    public void CleanOutputDirectory()
    {
        if (Directory.Exists(_outputDirectory))
        {
            Directory.Delete(_outputDirectory, recursive: true);
            _logger.LogInformation("Cleaned output directory {Output}", _outputDirectory);
        }

        Directory.CreateDirectory(_outputDirectory);
    }

    public async Task WriteTextAsync(string relativePath, string content, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_outputDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        await File.WriteAllTextAsync(fullPath, content, cancellationToken);
        _logger.LogDebug("Wrote {Path}", relativePath);
    }

    public async Task WriteBytesAsync(string relativePath, ReadOnlyMemory<byte> content, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_outputDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        await File.WriteAllBytesAsync(fullPath, content, cancellationToken);
        _logger.LogDebug("Wrote {Path} ({Bytes} bytes)", relativePath, content.Length);
    }

    public async Task CopyFileAsync(string sourcePath, string relativeOutputPath, CancellationToken cancellationToken = default)
    {
        var dest = Path.Combine(_outputDirectory, relativeOutputPath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(dest)!);
        await using var source = File.OpenRead(sourcePath);
        await using var destStream = File.Create(dest);
        await source.CopyToAsync(destStream, cancellationToken);
    }

    public Task EnsureDirectoryAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fullPath = Path.Combine(_outputDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(fullPath);
        return Task.CompletedTask;
    }
}
