using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MDWeb.Desktop.Composition;
using MDWeb.Desktop.Services.Abstractions;
using MDWeb.Desktop.ViewModels;
using MDWeb.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using SkyUI.Core;
using SkyUI.Core.Theming;
using SkyUI.Themes.Sky;

namespace MDWeb.Desktop;

public partial class App : Avalonia.Application
{
    private ServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        SkyTheme.Apply(this, new SkyThemeOptions
        {
            AccentColor = SkyThemeProperties.GetAccentOverride(this),
            Density = SkyThemeProperties.GetDensity(this),
        });

        var services = new ServiceCollection();
        services.AddDesktopServices();
        _serviceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var viewModel = _serviceProvider.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
            };
            viewModel.Initialize();

            desktop.ShutdownRequested += (_, _) =>
            {
                _serviceProvider.GetService<ISitePreviewService>()?.StopPreview();
                _serviceProvider.Dispose();
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
