using System.Collections.ObjectModel;
using System.Diagnostics;
using MDWeb.Desktop.Models;
using MDWeb.Desktop.Services.Abstractions;

namespace MDWeb.Desktop.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly IFolderPickerService _folderPickerService;
    private readonly IThemePathResolver _themePathResolver;
    private readonly ISiteGenerationService _siteGenerationService;
    private readonly ISitePreviewService _sitePreviewService;

    private string _sourceDirectory = string.Empty;
    private string _outputDirectory = string.Empty;
    private string _themeDirectory = string.Empty;
    private string _siteTitle = "Documentation";
    private string _statusMessage = "Pick a source folder to get started.";
    private Uri? _previewSource;
    private bool _isBusy;
    private bool _hasGeneratedSite;
    private BundledTheme? _selectedTheme;
    private bool _useCustomFooter;
    private string _customFooterHtml = string.Empty;
    private string _footerFilePath = string.Empty;
    private bool _isUpdatingThemeSelection;

    public MainWindowViewModel(
        IFolderPickerService folderPickerService,
        IThemePathResolver themePathResolver,
        ISiteGenerationService siteGenerationService,
        ISitePreviewService sitePreviewService)
    {
        _folderPickerService = folderPickerService;
        _themePathResolver = themePathResolver;
        _siteGenerationService = siteGenerationService;
        _sitePreviewService = sitePreviewService;

        LogEntries = new ObservableCollection<LogEntry>();
        BundledThemes = new ObservableCollection<BundledTheme>();

        BrowseSourceCommand = new AsyncRelayCommand(BrowseSourceAsync);
        BrowseOutputCommand = new AsyncRelayCommand(BrowseOutputAsync);
        BrowseThemeCommand = new AsyncRelayCommand(BrowseThemeAsync);
        BrowseFooterFileCommand = new AsyncRelayCommand(BrowseFooterFileAsync);
        GenerateCommand = new AsyncRelayCommand(GenerateAsync, () => CanGenerate);
        PreviewCommand = new AsyncRelayCommand(PreviewAsync, () => CanPreview);
        OpenInBrowserCommand = new RelayCommand(OpenInBrowser, () => CanPreview);
        RefreshPreviewCommand = new AsyncRelayCommand(PreviewAsync, () => CanPreview);
    }

    public ObservableCollection<LogEntry> LogEntries { get; }
    public ObservableCollection<BundledTheme> BundledThemes { get; }

    public string SourceDirectory
    {
        get => _sourceDirectory;
        set
        {
            if (!SetProperty(ref _sourceDirectory, value))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(OutputDirectory) && !string.IsNullOrWhiteSpace(value))
            {
                OutputDirectory = Path.Combine(value, "site");
            }

            RaiseCommandStates();
        }
    }

    public string OutputDirectory
    {
        get => _outputDirectory;
        set
        {
            if (SetProperty(ref _outputDirectory, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public string ThemeDirectory
    {
        get => _themeDirectory;
        set
        {
            if (!SetProperty(ref _themeDirectory, value))
            {
                return;
            }

            SyncSelectedThemeFromDirectory();
            RaiseCommandStates();
        }
    }

    public BundledTheme? SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (_isUpdatingThemeSelection)
            {
                SetProperty(ref _selectedTheme, value);
                return;
            }

            if (!SetProperty(ref _selectedTheme, value))
            {
                return;
            }

            if (value is not null)
            {
                ThemeDirectory = value.DirectoryPath;
            }
        }
    }

    public string SiteTitle
    {
        get => _siteTitle;
        set => SetProperty(ref _siteTitle, value);
    }

    public bool UseCustomFooter
    {
        get => _useCustomFooter;
        set => SetProperty(ref _useCustomFooter, value);
    }

    public string CustomFooterHtml
    {
        get => _customFooterHtml;
        set => SetProperty(ref _customFooterHtml, value);
    }

    public string FooterFilePath
    {
        get => _footerFilePath;
        set => SetProperty(ref _footerFilePath, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public Uri? PreviewSource
    {
        get => _previewSource;
        private set => SetProperty(ref _previewSource, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public bool HasGeneratedSite
    {
        get => _hasGeneratedSite;
        private set
        {
            if (SetProperty(ref _hasGeneratedSite, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public bool CanGenerate =>
        !IsBusy
        && Directory.Exists(SourceDirectory)
        && !string.IsNullOrWhiteSpace(OutputDirectory)
        && Directory.Exists(ThemeDirectory);

    public bool CanPreview =>
        !IsBusy
        && HasGeneratedSite
        && Directory.Exists(OutputDirectory);

    public AsyncRelayCommand BrowseSourceCommand { get; }
    public AsyncRelayCommand BrowseOutputCommand { get; }
    public AsyncRelayCommand BrowseThemeCommand { get; }
    public AsyncRelayCommand BrowseFooterFileCommand { get; }
    public AsyncRelayCommand GenerateCommand { get; }
    public AsyncRelayCommand PreviewCommand { get; }
    public RelayCommand OpenInBrowserCommand { get; }
    public AsyncRelayCommand RefreshPreviewCommand { get; }

    public void Initialize()
    {
        foreach (var theme in _themePathResolver.GetBundledThemes())
        {
            BundledThemes.Add(theme);
        }

        ThemeDirectory = _themePathResolver.ResolveDefaultThemeDirectory();
        AppendLog($"Default theme: {ThemeDirectory}");
    }

    private void SyncSelectedThemeFromDirectory()
    {
        if (string.IsNullOrWhiteSpace(ThemeDirectory))
        {
            return;
        }

        var fullPath = Path.GetFullPath(ThemeDirectory);
        var match = BundledThemes.FirstOrDefault(theme =>
            string.Equals(Path.GetFullPath(theme.DirectoryPath), fullPath, StringComparison.OrdinalIgnoreCase));

        _isUpdatingThemeSelection = true;
        SelectedTheme = match;
        _isUpdatingThemeSelection = false;
    }

    private async Task BrowseSourceAsync()
    {
        var path = await _folderPickerService.PickFolderAsync("Select markdown source folder", SourceDirectory);
        if (!string.IsNullOrWhiteSpace(path))
        {
            SourceDirectory = path;
            StatusMessage = "Source folder selected. Ready to generate.";
        }
    }

    private async Task BrowseOutputAsync()
    {
        var path = await _folderPickerService.PickFolderAsync("Select output folder", OutputDirectory);
        if (!string.IsNullOrWhiteSpace(path))
        {
            OutputDirectory = path;
        }
    }

    private async Task BrowseThemeAsync()
    {
        var path = await _folderPickerService.PickFolderAsync("Select theme folder", ThemeDirectory);
        if (!string.IsNullOrWhiteSpace(path))
        {
            ThemeDirectory = path;
        }
    }

    private async Task BrowseFooterFileAsync()
    {
        var path = await _folderPickerService.PickFileAsync("Select footer HTML file", FooterFilePath);
        if (!string.IsNullOrWhiteSpace(path))
        {
            FooterFilePath = path;
            UseCustomFooter = true;
        }
    }

    private async Task GenerateAsync()
    {
        if (!CanGenerate)
        {
            return;
        }

        IsBusy = true;
        StatusMessage = "Generating site...";
        AppendLog("Starting generation...");

        try
        {
            Directory.CreateDirectory(OutputDirectory);

            var request = new SiteGenerationRequest
            {
                SourceDirectory = SourceDirectory,
                OutputDirectory = OutputDirectory,
                ThemeDirectory = ThemeDirectory,
                SiteTitle = SiteTitle,
                FooterHtml = UseCustomFooter && !string.IsNullOrWhiteSpace(CustomFooterHtml)
                    ? CustomFooterHtml
                    : null,
                FooterFilePath = UseCustomFooter && string.IsNullOrWhiteSpace(CustomFooterHtml) && !string.IsNullOrWhiteSpace(FooterFilePath)
                    ? FooterFilePath
                    : null,
            };

            var result = await _siteGenerationService.GenerateAsync(request);

            if (result.Success)
            {
                HasGeneratedSite = true;
                StatusMessage = $"Generated {result.PagesGenerated} pages in {result.Duration.TotalSeconds:F1}s.";
                AppendLog(StatusMessage);
                AppendLog($"Output: {result.OutputDirectory}");
                await PreviewAsync();
            }
            else
            {
                StatusMessage = "Generation failed.";
                foreach (var error in result.Errors)
                {
                    AppendLog($"ERROR: {error}", isError: true);
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = "Generation failed with an unexpected error.";
            AppendLog($"ERROR: {ex.Message}", isError: true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task PreviewAsync()
    {
        if (!Directory.Exists(OutputDirectory))
        {
            StatusMessage = "Output folder does not exist yet.";
            return;
        }

        IsBusy = true;
        try
        {
            var url = await _sitePreviewService.StartPreviewAsync(OutputDirectory);
            if (string.IsNullOrWhiteSpace(url))
            {
                StatusMessage = "No HTML files found to preview.";
                PreviewSource = null;
                return;
            }

            PreviewSource = new Uri(url);
            HasGeneratedSite = true;
            StatusMessage = "Preview ready.";
            AppendLog($"Preview: {url}");
        }
        catch (Exception ex)
        {
            StatusMessage = "Failed to start preview server.";
            AppendLog($"ERROR: {ex.Message}", isError: true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OpenInBrowser()
    {
        if (PreviewSource is null)
        {
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = PreviewSource.ToString(),
            UseShellExecute = true,
        });
    }

    private void AppendLog(string message, bool isError = false)
    {
        LogEntries.Add(new LogEntry
        {
            Timestamp = DateTime.Now,
            Message = message,
            IsError = isError,
        });
    }

    private void RaiseCommandStates()
    {
        GenerateCommand.RaiseCanExecuteChanged();
        PreviewCommand.RaiseCanExecuteChanged();
        OpenInBrowserCommand.RaiseCanExecuteChanged();
        RefreshPreviewCommand.RaiseCanExecuteChanged();
        OnPropertyChanged(nameof(CanGenerate));
        OnPropertyChanged(nameof(CanPreview));
    }
}
