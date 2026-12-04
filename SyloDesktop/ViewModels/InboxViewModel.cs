using System.Collections.ObjectModel;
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
    public partial ObservableCollection<Suggestion> Suggestions { get; set; } = [];

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    [ObservableProperty]
    public partial string PingResult { get; set; } = string.Empty;

    [RelayCommand]
    public async Task PingServerAsync()
    {
        string response = await _mainViewModel.sylo.Ping();
        PingResult = $"Server responded: {response}";

        var workspaces = await _mainViewModel.sylo.GetWorkspaces();

        if (workspaces.Count == 0)
        {
            return;
        }

        Suggestions.Add(new Suggestion() { Workspace = workspaces[0], FileName = "Spec.pdf", Tags = [new SuggestedTag() { Name = "PDF", SuggestionSource = TagSuggestionSource.Applied }] });
    }
}