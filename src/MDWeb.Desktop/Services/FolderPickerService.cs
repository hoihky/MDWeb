using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using MDWeb.Desktop.Services.Abstractions;
using SkyUI.Controls;

namespace MDWeb.Desktop.Services;

public sealed class FolderPickerService : IFolderPickerService
{
    public async Task<string?> PickFolderAsync(string title, string? suggestedPath = null)
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop
            || desktop.MainWindow is null)
        {
            return null;
        }

        var folder = await SkyFilePicker.OpenFolderAsync(
            desktop.MainWindow,
            new SkyFilePickerOptions { Title = title });

        return folder?.Path.LocalPath;
    }

    public async Task<string?> PickFileAsync(string title, string? suggestedPath = null)
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop
            || desktop.MainWindow is null)
        {
            return null;
        }

        var file = await SkyFilePicker.OpenFileAsync(
            desktop.MainWindow,
            SkyFilePickerOptions.AllFiles(title));

        return file?.Path.LocalPath;
    }
}
