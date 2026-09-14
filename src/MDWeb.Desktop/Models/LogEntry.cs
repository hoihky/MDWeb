namespace MDWeb.Desktop.Models;

public sealed class LogEntry
{
    public required DateTime Timestamp { get; init; }
    public required string Message { get; init; }
    public bool IsError { get; init; }

    public string DisplayText => $"[{Timestamp:HH:mm:ss}] {Message}";
}
