using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace SyloDesktop.Converters;

public enum Icon
{
    Mailbox,
    Archive,
    Gear,
}

public class IconConverter : IValueConverter
{
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is null || value.GetType() == typeof(Icon)) {
            return null;
        }

        return Application.Current!.FindResource(value.ToString());
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}