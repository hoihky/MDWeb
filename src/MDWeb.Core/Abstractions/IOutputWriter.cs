namespace MDWeb.Core.Abstractions;

/// <summary>
/// Writes generated HTML and assets to the output directory.
/// </summary>
public interface IOutputWriter
{
    void SetOutputDirectory(string outputDirectory);
    Task WriteTextAsync(string relativePath, string content, CancellationToken cancellationToken = default);
    Task WriteBytesAsync(string relativePath, ReadOnlyMemory<byte> content, CancellationToken cancellationToken = default);
    Task CopyFileAsync(string sourcePath, string relativeOutputPath, CancellationToken cancellationToken = default);
    Task EnsureDirectoryAsync(string relativePath, CancellationToken cancellationToken = default);
    void CleanOutputDirectory();
}
