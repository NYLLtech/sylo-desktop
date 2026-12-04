using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls.Primitives;

namespace SyloDesktop.Controls;

public class Tag
{
    public required string Name { get; set; }
    public string? Color { get; set; }
    public required bool Muted { get; set; }
}

public class TagInput : TemplatedControl
{
    public static readonly StyledProperty<ObservableCollection<Tag>> TagsProperty =
        AvaloniaProperty.Register<TagInput, ObservableCollection<Tag>>(nameof(Tags));

    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<TagInput, string>(nameof(Text));

    public ObservableCollection<Tag> Tags
    {
        get => GetValue(TagsProperty);
        set => SetValue(TagsProperty, value);
    }

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}