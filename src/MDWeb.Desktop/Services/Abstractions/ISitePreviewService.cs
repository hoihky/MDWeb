namespace MDWeb.Desktop.Services.Abstractions;

public interface ISitePreviewService
{
    Task<string?> StartPreviewAsync(string outputDirectory, CancellationToken cancellationToken = default);
    void StopPreview();
}
