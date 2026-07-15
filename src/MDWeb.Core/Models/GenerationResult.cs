namespace MDWeb.Core.Models;

public sealed class GenerationResult
{
    public bool Success { get; init; }
    public int PagesGenerated { get; init; }
    public string OutputDirectory { get; init; } = string.Empty;
    public IReadOnlyList<string> Errors { get; init; } = [];
    public TimeSpan Duration { get; init; }
    public string? PdfOutputPath { get; init; }

    public static GenerationResult Ok(
        string outputDirectory,
        int pages,
        TimeSpan duration,
        string? pdfOutputPath = null) =>
        new()
        {
            Success = true,
            OutputDirectory = outputDirectory,
            PagesGenerated = pages,
            Duration = duration,
            PdfOutputPath = pdfOutputPath
        };

    public static GenerationResult Fail(IReadOnlyList<string> errors, TimeSpan duration) =>
        new() { Success = false, Errors = errors, Duration = duration };
}
