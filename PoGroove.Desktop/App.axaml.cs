using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using PoGroove.Desktop.Services;
using PoGroove.Desktop.ViewModels;
using PoGroove.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;

namespace PoGroove.Desktop;

public partial class App : Application
{
    public static IServiceProvider? Services { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ConfigureServices();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Initialize API service (load persisted token if any) before creating UI
            try
            {
                var api = Services!.GetRequiredService<IApiService>();
                api.InitializeAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to initialize ApiService: {ex.Message}");
            }

            // Mostrar MainWindow directamente; el LoginViewModel será la primera vista
            var mainVm = Services!.GetRequiredService<MainWindowViewModel>();
            desktop.MainWindow = new MainWindow
            {
                DataContext = mainVm
            };

            // Navegar al login para que sea la primera vista que vea el usuario
            var nav = Services.GetRequiredService<INavigationService>();
            nav.NavigateTo<LoginViewModel>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void ConfigureServices()
    {
        var services = new ServiceCollection();

        // HttpClient
        services.AddSingleton<HttpClient>(provider =>
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000/api/")
            };
            client.DefaultRequestHeaders.Add("User-Agent", "PoGroove-Desktop");
            return client;
        });

        // Services
        services.AddSingleton<IApiService, ApiService>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<IWindowService, WindowService>();
        services.AddSingleton<IAudioService, AudioService>();
        services.AddSingleton<IMusicLibraryService, MusicLibraryService>();
        services.AddSingleton<IEqualizerService, EqualizerService>();
        services.AddSingleton<IPlayStatService, PlayStatService>();
        services.AddSingleton<IUpHighService, UpHighService>();
        services.AddSingleton<IWebSyncService, WebSyncService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IFolderPickerService, FolderPickerService>();

        // ViewModels
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<LibraryViewModel>();
        services.AddTransient<PlayerViewModel>();
        services.AddTransient<EqualizerViewModel>();
        services.AddTransient<UpHighViewModel>();
        services.AddTransient<StatsViewModel>();

        Services = services.BuildServiceProvider();
    }
}