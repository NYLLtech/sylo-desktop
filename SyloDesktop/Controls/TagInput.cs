using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Input;

namespace SyloDesktop.Controls;

public class Tag
{
    public required string Name { get; set; }
    public string? Color { get; set; }
    public required bool Muted { get; set; }
}

public partial class TagInput : TemplatedControl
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

    private TextBox? _textBox;

    private static string ToRawTags(string tags)
    {
        return tags.Replace("\\", "\\\\").Replace(",", "\\,");
    }

    private void ParseRawTags()
    {
        StringBuilder stringBuilder = new();
        bool escape = false;

        foreach (char character in _textBox.Text)
        {
            if (escape)
            {
                escape = false;

                stringBuilder.Append(character);

                continue;
            }

            if (character == '\\')
            {
                escape = true;

                continue;
            }

            if (character == ',')
            {
                if (stringBuilder.Length == 0)
                {
                    continue;
                }

                Tags.Add(new Tag() { Name = stringBuilder.ToString(), Muted = true });

                stringBuilder.Clear();

                continue;
            }

            stringBuilder.Append(character);
        }

        _textBox.Text = ToRawTags(stringBuilder.ToString());
    }

    private void ParseTags()
    {
        StringBuilder stringBuilder = new();

        foreach (Tag tag in Tags)
        {
            stringBuilder.Append($"{ToRawTags(tag.Name)},");
        }

        stringBuilder.Append(_textBox.Text);

        Tags.Clear();

        _textBox.Text = stringBuilder.ToString();
    }

    private void TextBoxKeyDown(object? sender, KeyEventArgs keyEventArgs)
    {
        switch (keyEventArgs.Key)
        {
            case Key.OemComma:
                keyEventArgs.Handled = true;

                _textBox.Text += ',';

                ParseRawTags();

                break;

            default:
                break;
        }
    }

    [RelayCommand]
    public void SelectAll()
    {
        if (Tags.Count == 0)
        {
            return;
        }

        ParseTags();

        _textBox.SelectAll();
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _textBox?.KeyDown -= TextBoxKeyDown;

        _textBox = e.NameScope.Find<TextBox>("PART_TextBox");

        _textBox?.KeyDown += TextBoxKeyDown;

        PlatformHotkeyConfiguration hotkeys = this.GetPlatformSettings()?.HotkeyConfiguration;

        foreach (KeyGesture keyGesture in hotkeys?.SelectAll)
        {
            _textBox?.KeyBindings.Add(new KeyBinding
            {
                Gesture = keyGesture,
                Command = SelectAllCommand
            });
        }
    }
}