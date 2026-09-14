using MDWeb.Desktop.Services;
using MDWeb.Desktop.Services.Abstractions;
using MDWeb.Desktop.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MDWeb.Desktop.Composition;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDesktopServices(this IServiceCollection services)
    {
        services.AddSingleton<IFolderPickerService, FolderPickerService>();
        services.AddSingleton<IThemePathResolver, ThemePathResolver>();
        services.AddSingleton<ISiteGenerationService, SiteGenerationService>();
        services.AddSingleton<ILocalPreviewServer, LocalPreviewServer>();
        services.AddSingleton<ISitePreviewService, SitePreviewService>();
        services.AddSingleton<MainWindowViewModel>();
        return services;
    }
}
