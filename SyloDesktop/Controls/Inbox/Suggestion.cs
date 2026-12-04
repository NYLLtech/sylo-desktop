using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using SyloDesktop.ViewModels;

namespace SyloDesktop.Controls.Inbox;

public class Suggestion : TemplatedControl
{
    public static readonly StyledProperty<string> WorkspaceNameProperty =
        AvaloniaProperty.Register<Suggestion, string>(nameof(WorkspaceNameProperty));

    public static readonly StyledProperty<string> FileNameProperty =
        AvaloniaProperty.Register<Suggestion, string>(nameof(FileNameProperty));

    public static readonly StyledProperty<ObservableCollection<SuggestedTag>> TagsProperty =
        AvaloniaProperty.Register<Suggestion, ObservableCollection<SuggestedTag>>(nameof(Tags));

    public string WorkspaceName
    {
        get => GetValue(WorkspaceNameProperty);
        set => SetValue(WorkspaceNameProperty, value);
    }

    public string FileName
    {
        get => GetValue(FileNameProperty);
        set => SetValue(FileNameProperty, value);
    }

    public ObservableCollection<SuggestedTag> Tags
    {
        get => GetValue(TagsProperty);
        set => SetValue(TagsProperty, value);
    }
}