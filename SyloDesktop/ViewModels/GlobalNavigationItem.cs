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

public class WorkspaceGlobalNavigationItem : IGlobalNavigationItem
{
    public required Workspace Workspace { get; init; }

    public string Name => Workspace.Name;

    public string IconKey => "Icons.Archive";
}