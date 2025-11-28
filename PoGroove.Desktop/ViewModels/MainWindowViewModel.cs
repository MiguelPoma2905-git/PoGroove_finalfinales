using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.Services;
using System;
using System.Threading.Tasks;
using System.Linq;
using Avalonia.Threading;

namespace PoGroove.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly INavigationService _navigation_service;
    private readonly IAuthService _auth_service;
    private readonly IWindowService _windowService;
    private readonly INotificationService _notificationService;
    private readonly IAudioService _audioService;
    private readonly IMusicLibraryService _libraryService;
    private string? _previousViewName;

    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private string _currentViewTitle = "Inicio";

    [ObservableProperty]
    private string _userName = "Usuario Invitado";

    [ObservableProperty]
    private string _userEmail = "invitado@pogroove.com";

    [ObservableProperty]
    private string _notificationMessage = string.Empty;

    [ObservableProperty]
    private bool _notificationVisible;

    [ObservableProperty]
    private CurrentSong _currentSong = new();

    [ObservableProperty]
    private bool _isPlaying;

    [ObservableProperty]
    private double _currentPosition;

    [ObservableProperty]
    private double _totalDuration = 100;

    [ObservableProperty]
    private int _volume = 50;

    [ObservableProperty]
    private string _currentTime = "0:00";

    [ObservableProperty]
    private string _totalTime = "0:00";

    [ObservableProperty]
    private bool _canGoBack;

    public MainWindowViewModel(INavigationService navigationService, IAuthService authService, IWindowService windowService, INotificationService notificationService, IAudioService audioService, IMusicLibraryService libraryService)
    {
        _navigation_service = navigationService;
        _auth_service = authService;
        _windowService = windowService;
        _notificationService = notificationService;
        _audioService = audioService;
        _libraryService = libraryService;

        _navigation_service.NavigationChanged += OnNavigationChanged;
        _auth_service.UserChanged += OnAuthUserChanged;
        _notificationService.NotificationRaised += OnNotificationRaised;
        _audioService.PlaybackStarted += OnAudioPlaybackStarted;

        // load initial user data (if any)
        _ = LoadUserDataAsync();
    }

    private void OnNavigationChanged(object? sender, object? viewModel)
    {
        try
        {
            Console.WriteLine($" [MainWindowViewModel] Navigation changed. New ViewModel type: {viewModel?.GetType().Name ?? "null"}");
            CurrentView = viewModel;
            CanGoBack = _navigation_service.CanGoBack;
            UpdateViewTitle();

            // refresh user data for header (do not recreate the window here)
            var newName = viewModel?.GetType().Name;
            if (CurrentView is not null && newName != "LoginViewModel")
            {
                _ = LoadUserDataAsync();
            }

            Console.WriteLine($" [MainWindowViewModel] Navigation complete. CanGoBack: {CanGoBack}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($" [MainWindowViewModel] OnNavigationChanged exception: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }

    private void UpdateViewTitle()
    {
        CurrentViewTitle = CurrentView switch
        {
            LoginViewModel => "Iniciar Sesión",
            RegisterViewModel => "Crear Cuenta",
            LibraryViewModel => "Tu Biblioteca",
            PlayerViewModel => "Reproductor",
            EqualizerViewModel => "Ecualizador",
            UpHighViewModel => "Up High - Reseñas",
            StatsViewModel => "Estadísticas",
            _ => "PoGroove"
        };
    }

    private async Task LoadUserDataAsync()
    {
        try
        {
            var user = await _auth_service.GetCurrentUserAsync();
            if (user != null)
            {
                UserName = user.Username;
                UserEmail = user.Email;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ [MainWindowViewModel] LoadUserDataAsync error: {ex.Message}");
        }
    }

    private void OnAuthUserChanged(PoGroove.Desktop.Models.User? user)
    {
        try
        {
            if (user != null)
            {
                UserName = user.Username;
                UserEmail = user.Email;
            }
            else
            {
                UserName = "Usuario Invitado";
                UserEmail = "invitado@pogroove.com";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ [MainWindowViewModel] OnAuthUserChanged error: {ex.Message}");
        }
    }

    private async void OnNotificationRaised(string message)
    {
        try
        {
            NotificationMessage = message;
            NotificationVisible = true;

            // hide after 3 seconds
            await Task.Delay(3000);
            NotificationVisible = false;
            NotificationMessage = string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ [MainWindowViewModel] OnNotificationRaised error: {ex.Message}");
        }
    }

    [RelayCommand]
    private void NavigateToLibrary()
    {
        _navigation_service.NavigateTo<LibraryViewModel>();
    }

    [RelayCommand]
    private void NavigateToPlayer()
    {
        _navigation_service.NavigateTo<PlayerViewModel>();
    }


            private async void OnAudioPlaybackStarted(object? sender, EventArgs e)
            {
                try
                {
                    var path = _audioService.CurrentFilePath;
                    if (string.IsNullOrEmpty(path)) return;

                    var track = await _libraryService.GetTrackByFilePathAsync(path).ConfigureAwait(false);
                    if (track != null)
                    {
                        Dispatcher.UIThread.Post(() =>
                        {
                            CurrentSong.Title = track.Title;
                            CurrentSong.Artist = track.Artist;
                            CurrentSong.Album = track.Album;
                        });

                        var albums = await _libraryService.GetAlbumsAsync().ConfigureAwait(false);
                        var album = albums.FirstOrDefault(a => a.Id == track.AlbumId);
                        var art = album?.ArtworkPath ?? "/Assets/default-album.png";

                        Dispatcher.UIThread.Post(() =>
                        {
                            CurrentSong.AlbumArt = art;
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ [MainWindowViewModel] OnAudioPlaybackStarted error: {ex.Message}");
                }
            }
    [RelayCommand]
    private void NavigateToEqualizer()
    {
        _navigation_service.NavigateTo<EqualizerViewModel>();
    }

    [RelayCommand]
    private void NavigateToUpHigh()
    {
        _navigation_service.NavigateTo<UpHighViewModel>();
    }

    [RelayCommand]
    private void NavigateToStats()
    {
        _navigation_service.NavigateTo<StatsViewModel>();
    }

    [RelayCommand]
    private void GoBack()
    {
        _navigation_service.GoBack();
    }

    [RelayCommand]
    private void PlayPause() => IsPlaying = !IsPlaying;

    [RelayCommand]
    private void Previous() { }

    [RelayCommand]
    private void Next() { }

    [RelayCommand]
    private void Shuffle() { }

    [RelayCommand]
    private void Repeat() { }

    [RelayCommand]
    private async void Logout()
    {
        await LogoutAsync();
    }

    private async Task LogoutAsync()
    {
        await _auth_service.LogoutAsync();
        _navigation_service.NavigateTo<LoginViewModel>();
        UserName = "Usuario Invitado";
        UserEmail = "invitado@pogroove.com";
    }
}
