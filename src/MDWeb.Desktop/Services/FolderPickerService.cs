using Avalonia.Controls.ApplicationLifetimes;
using MDWeb.Desktop.Services.Abstractions;
using SastrugiUI.Controls;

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

        var folder = await SastrugiFilePicker.OpenFolderAsync(
            desktop.MainWindow,
            new SastrugiFilePickerOptions { Title = title });

        return folder?.Path.LocalPath;
    }

    public async Task<string?> PickFileAsync(string title, string? suggestedPath = null)
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop
            || desktop.MainWindow is null)
        {
            return null;
        }

        var file = await SastrugiFilePicker.OpenFileAsync(
            desktop.MainWindow,
            SastrugiFilePickerOptions.AllFiles(title));

        return file?.Path.LocalPath;
    }
}
