using CommunityToolkit.Mvvm.ComponentModel;
using SyloDesktop.Models;

namespace SyloDesktop.ViewModels;

public partial class WorkspaceViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial Workspace? CurrentWorkspace { get; set; }
}