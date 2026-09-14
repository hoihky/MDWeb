using System.Collections.Specialized;
using Avalonia.Controls;
using MDWeb.Desktop.ViewModels;

namespace MDWeb.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object? sender, EventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel)
        {
            return;
        }

        viewModel.LogEntries.CollectionChanged -= OnLogEntriesChanged;
        viewModel.LogEntries.CollectionChanged += OnLogEntriesChanged;
    }

    private void OnLogEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Add || ActivityLogList.ItemCount == 0)
        {
            return;
        }

        ActivityLogList.SelectedIndex = ActivityLogList.ItemCount - 1;
        ActivityLogList.ScrollIntoView(ActivityLogList.SelectedIndex);
    }
}
