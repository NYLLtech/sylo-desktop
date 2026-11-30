using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SyloDesktop.Models;
using SyloDesktop.Services;
using SyloDesktop.Services.SyloProtocol;

namespace SyloDesktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private SyloClient sylo;
    public ObservableCollection<IGlobalNavigationItem> GlobalNavItems { get; } = [
        new InboxGlobalNavigationItem {},
        new WorkspaceGlobalNavigationItem { Workspace = new Workspace { Id=0, Name="Documents", Root="~/Documents" } },
        new WorkspaceGlobalNavigationItem { Workspace = new Workspace { Id=1, Name="Images", Root="~/Images" } },
    ];

    public MainViewModel(SyloClient sylo)
    {
        this.sylo = sylo;
    }

    [ObservableProperty]
    public partial IGlobalNavigationItem? SelectedGlobalNavItem { get; set; }

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial string PingResult { get; set; } = string.Empty;

    [RelayCommand]
    public async Task PingServerAsync()
    {
        string response = await sylo.Ping();
        PingResult = $"Server responded: {response}";
    }

    partial void OnSelectedGlobalNavItemChanged(IGlobalNavigationItem? value)
    {
        if (value is null) return;

        if (value.GetType() == typeof(InboxGlobalNavigationItem)) {
            Console.WriteLine("Inbox selected!");
        }

        if (value.GetType() == typeof(WorkspaceGlobalNavigationItem))
        {
            Workspace workspace = ((WorkspaceGlobalNavigationItem) value).Workspace;

            Console.WriteLine($"{workspace.Id.ToString()} {workspace.Name} {workspace.Root}");
        }
    }
}
