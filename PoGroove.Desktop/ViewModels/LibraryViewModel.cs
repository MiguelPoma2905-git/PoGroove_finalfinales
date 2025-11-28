using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PoGroove.Desktop.ViewModels;

public partial class LibraryViewModel : ViewModelBase
{
    private readonly IMusicLibraryService _libraryService;
    private readonly IFolderPickerService _folderPickerService;
    private readonly IAudioService _audioService;

    [ObservableProperty]
    private ObservableCollection<Album> _albums = new();

    public bool HasAlbums => Albums != null && Albums.Count > 0;
    public bool IsAlbumListEmpty => !HasAlbums;

    private ObservableCollection<Album>? _albumsMonitor;

    partial void OnAlbumsChanged(ObservableCollection<Album> value)
    {
        if (_albumsMonitor != null)
            _albumsMonitor.CollectionChanged -= Albums_CollectionChanged;

        _albumsMonitor = value;

        if (_albumsMonitor != null)
            _albumsMonitor.CollectionChanged += Albums_CollectionChanged;

        OnPropertyChanged(nameof(HasAlbums));
        OnPropertyChanged(nameof(IsAlbumListEmpty));
    }

    private void Albums_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(HasAlbums));
        OnPropertyChanged(nameof(IsAlbumListEmpty));
    }

    [ObservableProperty]
    private ObservableCollection<Track> _tracks = new();

    [ObservableProperty]
    private Album? _selectedAlbum;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _viewMode = "Grid";

    [ObservableProperty]
    private string _statusMessage = "Selecciona una carpeta para comenzar";

    public LibraryViewModel(IMusicLibraryService libraryService, IFolderPickerService folderPickerService, IAudioService audioService)
    {
        _libraryService = libraryService;
        _folderPickerService = folderPickerService;
        _audioService = audioService;
    }

    [RelayCommand]
    private async Task LoadLibraryAsync()
    {
        IsLoading = true;
        StatusMessage = "Cargando biblioteca...";
        
        try
        {
            var albums = await _libraryService.GetAlbumsAsync();
            Albums = new ObservableCollection<Album>(albums);
            StatusMessage = albums.Count > 0 ? 
                $"Se cargaron {albums.Count} álbumes" : 
                "Selecciona una carpeta para comenzar";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ScanFolderAsync()
    {
        var folderPath = await _folderPickerService.PickFolderAsync();
        
        if (string.IsNullOrEmpty(folderPath))
            return;

        IsLoading = true;
        StatusMessage = $"Escaneando {folderPath}...";
        
        try
        {
            await _libraryService.ScanFolderAsync(folderPath);
            await LoadLibraryAsync();
            StatusMessage = $"Escaneo completado. {Albums.Count} álbumes encontrados.";
        }
        catch (System.Exception ex)
        {
            StatusMessage = $"Error al escanear carpeta: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SelectAlbum(Album album)
    {
        SelectedAlbum = album;
        IsLoading = true;
        
        try
        {
            var tracks = await _libraryService.GetTracksAsync(album.Id);
            Tracks = new ObservableCollection<Track>(tracks);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ToggleViewMode()
    {
        ViewMode = ViewMode == "Grid" ? "List" : "Grid";
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            await LoadLibraryAsync();
            return;
        }

        IsLoading = true;
        
        try
        {
            var results = await _libraryService.SearchAsync(SearchQuery);
            Albums = new ObservableCollection<Album>(results);
            StatusMessage = $"Se encontraron {results.Count} resultados para '{SearchQuery}'";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task PlayTrack(Track track)
    {
        try
        {
            StatusMessage = $"Reproduciendo: {track.Title}";
            await _audioService.LoadTrackAsync(track.FilePath);
            await _audioService.PlayAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error reproduciendo: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task PlayAlbum(Album album)
    {
        if (album == null) return;
        IsLoading = true;
        try
        {
            var tracks = await _libraryService.GetTracksAsync(album.Id);
            if (tracks.Count > 0)
            {
                // play first track
                var first = tracks[0];
                await PlayTrack(first);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void DeselectAlbum()
    {
        SelectedAlbum = null;
        Tracks.Clear();
    }
}