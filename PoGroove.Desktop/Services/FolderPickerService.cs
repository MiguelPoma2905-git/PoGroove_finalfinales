using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;

namespace PoGroove.Desktop.Services;

public class FolderPickerService : IFolderPickerService
{
    public async Task<string?> PickFolderAsync()
    {
        var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var window = lifetime?.MainWindow;

        if (window == null)
            return null;

        var dialog = new OpenFolderDialog
        {
            Title = "Selecciona una carpeta con música"
        };

        return await dialog.ShowAsync(window);
    }
}