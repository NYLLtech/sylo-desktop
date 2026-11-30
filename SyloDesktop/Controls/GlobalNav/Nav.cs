using System;
using Avalonia.Controls;
using SyloDesktop.ViewModels;

namespace SyloDesktop.Controls.GlobalNav;

class Nav : ListBox
{
    protected override Type StyleKeyOverride => typeof(ListBox);

    protected override void PrepareContainerForItemOverride(
        Control container,
        object? item,
        int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);

        if (container is ListBoxItem listBoxItem)
        {
            listBoxItem.Classes.Set("separator", item is GlobalNavigationSeparator);

            if (item is GlobalNavigationSeparator)
            {
                listBoxItem.IsEnabled = false;
                listBoxItem.Focusable = false;
            }
        }
    }
}