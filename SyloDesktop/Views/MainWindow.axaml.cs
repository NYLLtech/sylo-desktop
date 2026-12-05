using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using SyloDesktop.ViewModels;

namespace SyloDesktop.Views;

public partial class MainWindow : Window
{
    private object? _previouslySelectedItem;

    public MainWindow()
    {
        InitializeComponent();

        GlobalNav.SelectionChanged += OnGlobalNavSelectionChangedAsync;
    }
    
    private async Task OpenWorkspace()
    {
        IReadOnlyList<IStorageFolder> folders = await StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                Title = "Open workspace",
                AllowMultiple = false
            });

        if (folders.Count == 0)
        {
            return;
        }

        string path = folders[0].Path.LocalPath;

        if (DataContext is null)
        {
            return;
        }

        MainViewModel viewModel = (MainViewModel) DataContext;

        await viewModel.OpenWorkspace(path);
    }

    private async void OnGlobalNavSelectionChangedAsync(object? sender, SelectionChangedEventArgs e)
    {
        if (GlobalNav.SelectedItem is OpenGlobalNavigationItem)
        {
            GlobalNav.SelectedItem = _previouslySelectedItem;
            
            await OpenWorkspace();
        }

        _previouslySelectedItem = GlobalNav.SelectedItem;
    }
}