using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.Services;
using System;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace PoGroove.Desktop.ViewModels;

public partial class PlayerViewModel : ViewModelBase, IDisposable
{
    private readonly IAudioService _audioService;
    private readonly IPlayStatService _playStatService;
    private readonly IMusicLibraryService _libraryService;

    [ObservableProperty]
    private Track? _currentTrack;

    [ObservableProperty]
    private bool _isPlaying;

    [ObservableProperty]
    private double _currentPosition;

    [ObservableProperty]
    private double _duration;

    [ObservableProperty]
    private int _volume = 50;

    [ObservableProperty]
    private bool _isShuffle;

    [ObservableProperty]
    private bool _isRepeat;

    [ObservableProperty]
    private string _currentTime = "0:00";

    [ObservableProperty]
    private string _totalTime = "0:00";

    [ObservableProperty]
    private ObservableCollection<Track> _playlist = new();

    [ObservableProperty]
    private int _currentTrackIndex = -1;

    public PlayerViewModel(IAudioService audioService, IPlayStatService playStatService, IMusicLibraryService libraryService)
    {
        _audioService = audioService;
        _playStatService = playStatService;
        _libraryService = libraryService;

        _audioService.PositionChanged += OnPositionChanged;
        _audioService.PlaybackStarted += OnPlaybackStarted;
        _audioService.PlaybackPaused += OnPlaybackPaused;
        _audioService.TrackEnded += OnTrackEnded;
    }

    private void OnPositionChanged(object? sender, TimeSpan position)
    {
        CurrentPosition = position.TotalSeconds;
        CurrentTime = FormatTime(position);
    }

    private void OnPlaybackStarted(object? sender, EventArgs e)
    {
        IsPlaying = true;
    }

    private void OnPlaybackPaused(object? sender, EventArgs e)
    {
        IsPlaying = false;
    }

    private async void OnTrackEnded(object? sender, EventArgs e)
    {
        if (IsRepeat && CurrentTrack != null)
        {
            // Repetir la misma canción
            await PlayTrackAsync(CurrentTrack);
        }
        else
        {
            await NextAsync();
        }
    }

    [RelayCommand]
    private async Task PlayPauseAsync()
    {
        if (_audioService.IsPlaying)
        {
            await _audioService.PauseAsync();
        }
        else
        {
            if (string.IsNullOrEmpty(_audioService.CurrentFilePath) && CurrentTrack != null)
            {
                await PlayTrackAsync(CurrentTrack);
            }
            else
            {
                await _audioService.PlayAsync();
            }
        }
    }

    [RelayCommand]
    private async Task PlayTrackAsync(Track track)
    {
        try
        {
            CurrentTrack = track;
            await _audioService.LoadTrackAsync(track.FilePath);
            await _audioService.PlayAsync();
            
            Duration = track.Duration;
            TotalTime = FormatTime(TimeSpan.FromSeconds(track.Duration));

            await _playStatService.RecordPlayAsync(track.Id);

            // Actualizar índice actual si está en playlist
            CurrentTrackIndex = Playlist.IndexOf(track);
        }
        catch (Exception ex)
        {
            // TODO: Mostrar error al usuario
            Console.WriteLine($"Error al reproducir: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task NextAsync()
    {
        if (Playlist.Count == 0) return;

        var nextIndex = GetNextTrackIndex();
        if (nextIndex >= 0 && nextIndex < Playlist.Count)
        {
            await PlayTrackAsync(Playlist[nextIndex]);
        }
    }

    [RelayCommand]
    private async Task PreviousAsync()
    {
        if (CurrentPosition > 3 || CurrentTrackIndex <= 0)
        {
            // Reiniciar canción actual
            await _audioService.SeekAsync(TimeSpan.Zero);
        }
        else
        {
            // Canción anterior
            var prevIndex = CurrentTrackIndex - 1;
            if (prevIndex >= 0 && prevIndex < Playlist.Count)
            {
                await PlayTrackAsync(Playlist[prevIndex]);
            }
        }
    }

    [RelayCommand]
    private async Task SeekAsync(double seconds)
    {
        await _audioService.SeekAsync(TimeSpan.FromSeconds(seconds));
    }

    [RelayCommand]
    private void ToggleShuffle()
    {
        IsShuffle = !IsShuffle;
        // TODO: Reordenar playlist si está activo
    }

    [RelayCommand]
    private void ToggleRepeat()
    {
        IsRepeat = !IsRepeat;
    }

    [RelayCommand]
    private async Task LoadAlbumTracksAsync(Album album)
    {
        var tracks = await _libraryService.GetTracksAsync(album.Id);
        Playlist = new ObservableCollection<Track>(tracks);
        
        if (tracks.Count > 0)
        {
            await PlayTrackAsync(tracks[0]);
        }
    }

    [RelayCommand]
    private void AddToQueue(Track track)
    {
        Playlist.Add(track);
    }

    [RelayCommand]
    private void RemoveFromQueue(Track track)
    {
        Playlist.Remove(track);
    }

    [RelayCommand]
    private void ClearQueue()
    {
        Playlist.Clear();
        CurrentTrackIndex = -1;
    }

    partial void OnVolumeChanged(int value)
    {
        _audioService.SetVolume(value / 100.0f);
    }

    private int GetNextTrackIndex()
    {
        if (Playlist.Count == 0) return -1;

        if (IsShuffle)
        {
            var random = new Random();
            return random.Next(0, Playlist.Count);
        }
        else
        {
            return (CurrentTrackIndex + 1) % Playlist.Count;
        }
    }

    private string FormatTime(TimeSpan time)
    {
        return time.TotalHours >= 1 
            ? $"{(int)time.TotalHours}:{time:mm\\:ss}"
            : $"{time:m\\:ss}";
    }

    public void Dispose()
    {
        _audioService.PositionChanged -= OnPositionChanged;
        _audioService.PlaybackStarted -= OnPlaybackStarted;
        _audioService.PlaybackPaused -= OnPlaybackPaused;
        _audioService.TrackEnded -= OnTrackEnded;
        
        // no base.Dispose() because ViewModelBase doesn't declare Dispose
    }
}