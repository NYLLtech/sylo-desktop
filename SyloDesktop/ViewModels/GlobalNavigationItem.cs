using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using SyloDesktop.Converters;
using SyloDesktop.Models;

namespace SyloDesktop.ViewModels;

public interface IGlobalNavigationItem
{
    public string Name { get; }
    public Icon Icon { get; }
};

public class InboxGlobalNavigationItem : IGlobalNavigationItem
{
    public string Name => "Inbox";

    public Icon Icon => Icon.Mailbox;
}

public class SettingsGlobalNavigationItem : IGlobalNavigationItem
{
    public string Name => "Settings";

    public Icon Icon => Icon.Gear;
}

public class OpenGlobalNavigationItem : IGlobalNavigationItem
{
    public string Name => "Open";

    public Icon Icon => Icon.FolderOpen;
}

public class GlobalNavigationSeparator : IGlobalNavigationItem
{
    public string Name => string.Empty;

    public Icon Icon => Icon.None;
}

public class WorkspaceGlobalNavigationItem : IGlobalNavigationItem
{
    public required Workspace Workspace { get; init; }

    public string Name => Workspace.Name;

    public Icon Icon => Icon.Archive;
}

public class GlobalNavigationItems : ObservableCollection<IGlobalNavigationItem>
{
    public GlobalNavigationItems() {
        Add(new InboxGlobalNavigationItem {});
        Add(new SettingsGlobalNavigationItem {});
        Add(new OpenGlobalNavigationItem {});
        Add(new GlobalNavigationSeparator {});
    }

    public void AddWorkspace(Workspace workspace)
    {
        Add(new WorkspaceGlobalNavigationItem { Workspace = workspace });
    }
}