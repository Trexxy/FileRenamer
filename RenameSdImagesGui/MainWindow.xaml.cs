using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using RenameSdImagesGui.ViewModels;

namespace RenameSdImagesGui;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        var vm = new MainViewModel();
        DataContext = vm;
        vm.LogEntries.CollectionChanged += LogEntries_CollectionChanged;
    }

    private void LogEntries_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && LogList.Items.Count > 0)
            Dispatcher.InvokeAsync(() => LogList.ScrollIntoView(LogList.Items[^1]));
    }
}
