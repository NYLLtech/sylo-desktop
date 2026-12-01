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

        Workspace documents = new() { Id=0, Name="Documents", Root="~/Documents", Status= "Your workspace is in good shape." };
        Workspace images = new() { Id=1, Name="Images", Root="~/Images", Status= "Some files are waiting to be classified." };

        _mainViewModel.GlobalNavItems.AddWorkspace(documents);
        _mainViewModel.GlobalNavItems.AddWorkspace(images);
    }
}