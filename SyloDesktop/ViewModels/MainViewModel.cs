using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SyloDesktop.Models;
using SyloDesktop.Services;
using SyloDesktop.Services.SyloProtocol;

namespace SyloDesktop.ViewModels;

public enum Page
{
    Inbox,
    Settings,
    Open,
    Workspace,
}

public partial class MainViewModel : ViewModelBase
{
    public Sylo sylo;
    public GlobalNavigationItems GlobalNavItems { get; } = new();

    public Dictionary<Page, ViewModelBase> Pages;

    public MainViewModel(Sylo sylo)
    {
        this.sylo = sylo;

        Pages = new()
        {
            [Page.Inbox] = new InboxViewModel(this),
            [Page.Settings] = new SettingsViewModel(),
            [Page.Workspace] = new WorkspaceViewModel(),
        };

        SelectedGlobalNavItem = GlobalNavItems[0];
        CurrentPage = Pages[Page.Inbox];
    }

    [ObservableProperty]
    public partial IGlobalNavigationItem? SelectedGlobalNavItem { get; set; }

    [ObservableProperty]
    public partial object CurrentPage { get; set; }

    partial void OnSelectedGlobalNavItemChanged(IGlobalNavigationItem? value)
    {
        if (value is null) return;

        switch (value) {
            case OpenGlobalNavigationItem: return;
        }

        Page selectedPage = value switch
        {
            InboxGlobalNavigationItem => Page.Inbox,
            SettingsGlobalNavigationItem => Page.Settings,
            WorkspaceGlobalNavigationItem => Page.Workspace,
            _ => throw new UnreachableException(),
        };

        CurrentPage = Pages[selectedPage];

        if (value is WorkspaceGlobalNavigationItem workspaceNavItem)
        {
            WorkspaceViewModel workspaceViewModel = (WorkspaceViewModel)CurrentPage;
            Workspace workspace = workspaceNavItem.Workspace;

            workspaceViewModel.CurrentWorkspace = workspace;
        }
    }

    async public Task OpenWorkspace(string path)
    {
        Workspace workspace = await sylo.OpenWorkspace(path);

        GlobalNavItems.AddWorkspace(workspace);
    }
}
