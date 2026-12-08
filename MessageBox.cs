using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;

namespace DeleteConfirmation;

public enum MessageBoxButtons { Ok, YesNo }
public enum MessageBoxResult { No, Yes, Ok }

public static class MessageBox
{
    public static Task<MessageBoxResult> Show(Window owner, string message, string title,
        MessageBoxButtons buttons = MessageBoxButtons.Ok)
    {
        var dialog = new Window
        {
            Title = title,
            Width = 420,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };

        var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
        if (buttons == MessageBoxButtons.YesNo)
        {
            AddButton("Так (Yes)", MessageBoxResult.Yes);
            AddButton("Ні (No)", MessageBoxResult.No, true);
        }
        else
        {
            AddButton("OK", MessageBoxResult.Ok, true);
        }

        dialog.Content = new StackPanel
        {
            Margin = new Thickness(20),
            Spacing = 20,
            Children =
            {
                new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap },
                actions
            }
        };
        dialog.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape)
                dialog.Close(MessageBoxResult.No);
        };
        return dialog.ShowDialog<MessageBoxResult>(owner);

        void AddButton(string text, MessageBoxResult result, bool isDefault = false)
        {
            var button = new Button { Content = text, MinWidth = 90, IsDefault = isDefault };
            button.Click += (_, _) => dialog.Close(result);
            actions.Children.Add(button);
        }
    }
}
