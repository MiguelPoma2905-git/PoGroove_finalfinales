using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using PoGroove.Desktop.Views;
using System;

namespace PoGroove.Desktop.Services;

public class WindowService : IWindowService
{
    public void RestartMainWindow(object dataContext)
    {
        try
        {
            var app = Application.Current;
            if (app == null) return;

            if (app.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var old = desktop.MainWindow;
                // create new main window with same data context
                var nw = new MainWindow
                {
                    DataContext = dataContext
                };

                // replace and show
                desktop.MainWindow = nw;
                try { old?.Close(); } catch { }
                nw.Show();
                Console.WriteLine("🔁 MainWindow restarted by WindowService");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ WindowService.RestartMainWindow error: {ex.Message}");
        }
    }
}
