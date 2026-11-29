using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace SyloDesktop.Controls.WorkspaceNav;

public class NavItem : TemplatedControl
{
    public static readonly StyledProperty<string> LabelProperty =
        AvaloniaProperty.Register<NavItem, string>(nameof(Label));

    public static readonly StyledProperty<Geometry> IconProperty =
        AvaloniaProperty.Register<NavItem, Geometry>(nameof(Icon));

    public string Label
    {
        get => GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    public Geometry Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
}