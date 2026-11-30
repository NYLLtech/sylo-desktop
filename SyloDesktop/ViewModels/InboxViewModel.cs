using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SyloDesktop.Models;

namespace SyloDesktop.ViewModels;

public partial class InboxViewModel : ViewModelBase
{
    private readonly MainViewModel _mainViewModel;

    public InboxViewModel(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
    }

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial string PingResult { get; set; } = string.Empty;

    [RelayCommand]
    public async Task PingServerAsync()
    {
        string response = await _mainViewModel.sylo.Ping();
        PingResult = $"Server responded: {response}";

        Workspace documents = new() { Id=0, Name="Documents", Root="~/Documents" };
        Workspace images = new() { Id=1, Name="Images", Root="~/Images" };

        _mainViewModel.GlobalNavItems.AddWorkspace(documents);
        _mainViewModel.GlobalNavItems.AddWorkspace(images);
    }
}