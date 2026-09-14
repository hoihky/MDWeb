namespace MDWeb.Desktop.Services.Abstractions;

public interface ILocalPreviewServer : IDisposable
{
    bool IsRunning { get; }
    int Port { get; }
    string? RootDirectory { get; }
    string BaseUrl { get; }

    Task StartAsync(string rootDirectory, CancellationToken cancellationToken = default);
    void Stop();
}
