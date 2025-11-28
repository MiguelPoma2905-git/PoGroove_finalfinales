using Avalonia.Controls;
using Avalonia.Interactivity;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.ViewModels;

namespace PoGroove.Desktop.Views;

public partial class LibraryView : UserControl
{
    public LibraryView()
    {
        InitializeComponent();
    }

    private void OnAlbumClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var album = btn.CommandParameter as Album ?? btn.DataContext as Album;
            if (album == null) return;
            if (DataContext is LibraryViewModel vm)
            {
                vm.SelectAlbumCommand.Execute(album);
            }
        }
    }

    private void OnPlayAlbumClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var album = btn.CommandParameter as Album ?? btn.DataContext as Album;
            if (album == null) return;

            if (DataContext is LibraryViewModel vm)
            {
                vm.PlayAlbumCommand.Execute(album);
            }
        }
    }

    private void OnDeselectClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LibraryViewModel vm)
        {
            vm.DeselectAlbumCommand.Execute(null);
        }
    }
}