using System.Collections.ObjectModel;
using SyloDesktop.Models;

namespace SyloDesktop.ViewModels;

public enum TagSuggestionSource
{
    /// <remarks>
    /// For cases where the tag is already applied to the file.
    /// </remarks>
    Applied,

    Pattern,
    Algorithm,
}

public class SuggestedTag
{
    public required string Name { get; set; }
    public required TagSuggestionSource SuggestionSource { get; set; }
}

public class Suggestion
{
    public required Workspace Workspace { get; set; }
    public required string FileName { get; set; }
    public required ObservableCollection<SuggestedTag> Tags { get; set; }
}