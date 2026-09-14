using System.Net;
using System.Net.Sockets;
using System.Text;
using MDWeb.Desktop.Services.Abstractions;

namespace MDWeb.Desktop.Services;

public sealed class LocalPreviewServer : ILocalPreviewServer
{
    private HttpListener? _listener;
    private CancellationTokenSource? _listenCts;
    private Task? _listenTask;
    private string? _rootDirectory;

    public bool IsRunning => _listener?.IsListening == true;
    public int Port { get; private set; }
    public string? RootDirectory => _rootDirectory;
    public string BaseUrl => Port > 0 ? $"http://127.0.0.1:{Port}/" : string.Empty;

    public Task StartAsync(string rootDirectory, CancellationToken cancellationToken = default)
    {
        Stop();

        _rootDirectory = Path.GetFullPath(rootDirectory);
        if (!Directory.Exists(_rootDirectory))
        {
            throw new DirectoryNotFoundException($"Preview directory not found: {_rootDirectory}");
        }

        Port = GetFreePort();
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");
        _listener.Start();

        _listenCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _listenTask = Task.Run(() => ListenLoopAsync(_listenCts.Token), CancellationToken.None);

        return Task.CompletedTask;
    }

    public void Stop()
    {
        _listenCts?.Cancel();

        if (_listener is { IsListening: true })
        {
            _listener.Stop();
        }

        _listener?.Close();
        _listener = null;
        _listenCts?.Dispose();
        _listenCts = null;
        _listenTask = null;
        _rootDirectory = null;
        Port = 0;
    }

    public void Dispose() => Stop();

    private async Task ListenLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested && _listener is { IsListening: true })
        {
            try
            {
                var context = await _listener.GetContextAsync().WaitAsync(cancellationToken);
                _ = Task.Run(() => HandleRequestAsync(context), CancellationToken.None);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (HttpListenerException)
            {
                break;
            }
        }
    }

    private async Task HandleRequestAsync(HttpListenerContext context)
    {
        try
        {
            var requestPath = context.Request.Url?.AbsolutePath ?? "/";
            var relativePath = Uri.UnescapeDataString(requestPath.TrimStart('/'));
            if (string.IsNullOrEmpty(relativePath))
            {
                relativePath = "index.html";
            }

            var filePath = Path.GetFullPath(Path.Combine(_rootDirectory!, relativePath));
            if (!filePath.StartsWith(_rootDirectory!, StringComparison.OrdinalIgnoreCase)
                || !File.Exists(filePath))
            {
                await WriteNotFoundAsync(context.Response);
                return;
            }

            var contentType = GetContentType(filePath);
            var bytes = await File.ReadAllBytesAsync(filePath);
            context.Response.StatusCode = 200;
            context.Response.ContentType = contentType;
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes);
        }
        catch
        {
            context.Response.StatusCode = 500;
        }
        finally
        {
            context.Response.Close();
        }
    }

    private static async Task WriteNotFoundAsync(HttpListenerResponse response)
    {
        const string body = "<html><body><h1>404 Not Found</h1></body></html>";
        var bytes = Encoding.UTF8.GetBytes(body);
        response.StatusCode = 404;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
    }

    private static string GetContentType(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return extension switch
        {
            ".html" or ".htm" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".js" => "application/javascript; charset=utf-8",
            ".json" => "application/json; charset=utf-8",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".svg" => "image/svg+xml",
            ".woff" => "font/woff",
            ".woff2" => "font/woff2",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream",
        };
    }

    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }
}
