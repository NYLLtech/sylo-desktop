using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SyloDesktop.Models;
using SyloDesktop.Services;
using SyloDesktop.Services.SyloProtocol;
using SyloDesktop.Views;

namespace SyloDesktop.ViewModels;

public enum Page
{
    Inbox,
    Settings,
    Workspace,
}

public partial class MainViewModel : ViewModelBase
{
    private SyloClient sylo;
    public GlobalNavigationItems GlobalNavItems { get; } = new();

    public Dictionary<Page, UserControl> Pages = new() {
        [Page.Inbox] = new InboxPage(),
        [Page.Settings] = new SettingsPage(),
        [Page.Workspace] = new WorkspacePage(),
    };

    public MainViewModel(SyloClient sylo)
    {
        this.sylo = sylo;

        CurrentPage = Pages[Page.Inbox];
    }

    [ObservableProperty]
    public partial IGlobalNavigationItem? SelectedGlobalNavItem { get; set; }

    [ObservableProperty]
    public partial UserControl CurrentPage { get; set; }

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial string PingResult { get; set; } = string.Empty;

    [RelayCommand]
    public async Task PingServerAsync()
    {
        string response = await sylo.Ping();
        PingResult = $"Server responded: {response}";

        Workspace documents = new() { Id=0, Name="Documents", Root="~/Documents" };
        Workspace images = new() { Id=1, Name="Images", Root="~/Images" };

        GlobalNavItems.AddWorkspace(documents);
        GlobalNavItems.AddWorkspace(images);
    }

    partial void OnSelectedGlobalNavItemChanged(IGlobalNavigationItem? value)
    {
        if (value is null) return;

        Page selectedPage = value switch
        {
            InboxGlobalNavigationItem => Page.Inbox,
            SettingsGlobalNavigationItem => Page.Settings,
            WorkspaceGlobalNavigationItem => Page.Workspace,
            _ => throw new UnreachableException(),
        };

        if (selectedPage == Page.Workspace) {
            Workspace workspace = ((WorkspaceGlobalNavigationItem) value).Workspace;

            Console.WriteLine($"{workspace.Id} {workspace.Name} {workspace.Root}");
        }

        CurrentPage = Pages[selectedPage];
    }
}
