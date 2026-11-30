using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using SyloDesktop.Models;

namespace SyloDesktop.ViewModels;

public interface IGlobalNavigationItem
{
    public string Name { get; }
    public string IconKey { get; }
};

public class InboxGlobalNavigationItem : IGlobalNavigationItem
{
    public string Name => "Inbox";

    public string IconKey => "Icons.Mailbox";
}

public class SettingsGlobalNavigationItem : IGlobalNavigationItem
{
    public string Name => "Settings";

    public string IconKey => string.Empty;
}

public class GlobalNavigationSeparator : IGlobalNavigationItem
{
    public string Name => string.Empty;

    public string IconKey => string.Empty;
}

public class WorkspaceGlobalNavigationItem : IGlobalNavigationItem
{
    public required Workspace Workspace { get; init; }

    public string Name => Workspace.Name;

    public string IconKey => "Icons.Archive";
}

public class GlobalNavigationItems : ObservableCollection<IGlobalNavigationItem>
{
    public GlobalNavigationItems() {
        Add(new InboxGlobalNavigationItem {});
        Add(new SettingsGlobalNavigationItem {});
        Add(new GlobalNavigationSeparator {});
    }

    public void AddWorkspace(Workspace workspace)
    {
        Add(new WorkspaceGlobalNavigationItem { Workspace = workspace });
    }
}