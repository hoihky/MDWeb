namespace MDWeb.Desktop.Services.Abstractions;

public interface IFolderPickerService
{
    Task<string?> PickFolderAsync(string title, string? suggestedPath = null);
    Task<string?> PickFileAsync(string title, string? suggestedPath = null);
}
