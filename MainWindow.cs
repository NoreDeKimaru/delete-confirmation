using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DeleteConfirmation;

public class MainWindow : Window
{
    private readonly ObservableCollection<string> _tasks;
    private readonly ListBox _list = new();
    private readonly Label _count = new();

    public MainWindow()
    {
        Title = "Підтвердження видалення";
        Width = 480;
        Height = 330;
        MinWidth = 360;
        MinHeight = 260;

        var tasks = new[] { "Підготувати звіт", "Перевірити тести", "Оновити документацію" };
        _tasks = new ObservableCollection<string>(tasks);
        _list.ItemsSource = _tasks;
        AutomationProperties.SetName(_list, "Завдання");

        var deleteButton = new Button { Content = "Видалити" };
        deleteButton.Click += Delete_Click;

        var layout = new Grid { Margin = new Thickness(16), RowDefinitions = new RowDefinitions("*,Auto,Auto") };
        layout.Children.Add(_list);
        Grid.SetRow(deleteButton, 1);
        deleteButton.Margin = new Thickness(0, 12, 0, 8);
        layout.Children.Add(deleteButton);
        Grid.SetRow(_count, 2);
        layout.Children.Add(_count);
        Content = layout;
        UpdateCount();
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (_list.SelectedItem is not string selected)
        {
            await MessageBox.Show(this, "Спочатку виберіть завдання.", "Попередження");
            return;
        }

        var result = await MessageBox.Show(this, $"Видалити «{selected}»?", "Підтвердження", MessageBoxButtons.YesNo);
        if (result != MessageBoxResult.Yes)
            return;

        _tasks.Remove(selected);
        UpdateCount();
    }

    private void UpdateCount() => _count.Content = $"Кількість завдань: {_tasks.Count}";
}
