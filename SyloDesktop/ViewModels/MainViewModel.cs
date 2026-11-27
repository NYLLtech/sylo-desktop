using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SyloDesktop.Services;

namespace SyloDesktop.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private ISyloProcessService sylo;

    public MainViewModel(ISyloProcessService sylo)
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
        Task.Run(async () => {
            await sylo.InvokeAsync("initialize", new object?[] {});
        }).GetAwaiter().GetResult();

        string response = await sylo.InvokeAsync<string>("ping", new object?[] {});
        PingResult = $"Server responded: {response}";
    }
}
