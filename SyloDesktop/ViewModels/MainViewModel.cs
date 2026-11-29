using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SyloDesktop.Services;
using SyloDesktop.Services.SyloProtocol;

namespace SyloDesktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private SyloClient sylo;

    public MainViewModel(SyloClient sylo)
    {
        this.sylo = sylo;
    }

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
}
