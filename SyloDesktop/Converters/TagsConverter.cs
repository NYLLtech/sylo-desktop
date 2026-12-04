using System;
using System.Collections.ObjectModel;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using SyloDesktop.Controls;
using SyloDesktop.ViewModels;

namespace SyloDesktop.Converters;

public class TagsConverter : IValueConverter
{
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is ObservableCollection<SuggestedTag> suggestedTags) {
            ObservableCollection<Tag> tags = [];

            foreach (SuggestedTag suggestedTag in suggestedTags)
            {    
                bool muted = suggestedTag.SuggestionSource != TagSuggestionSource.Applied;

                Tag tag = new()
                {
                    Name = suggestedTag.Name,
                    Muted = muted,
                };

                tags.Add(tag);
            }

            return tags;
        }

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}