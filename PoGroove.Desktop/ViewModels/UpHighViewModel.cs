using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace PoGroove.Desktop.ViewModels;

public partial class UpHighViewModel : ViewModelBase
{
    private readonly IUpHighService _upHighService;
    private readonly IMusicLibraryService _libraryService;

    [ObservableProperty]
    private ObservableCollection<Album> _albums = new();

    [ObservableProperty]
    private ObservableCollection<AlbumReview> _publicReviews = new();

    [ObservableProperty]
    private ObservableCollection<AlbumReview> _myReviews = new();

    [ObservableProperty]
    private Album? _selectedAlbum;

    [ObservableProperty]
    private int _rating = 3;

    [ObservableProperty]
    private string _selectedGenre = "Rock";

    [ObservableProperty]
    private string _reviewText = string.Empty;

    [ObservableProperty]
    private bool _isPublishing;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _selectedFilterGenre = "Todos";

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    public ObservableCollection<string> Genres { get; } = new()
    {
        "Rock", "Pop", "Jazz", "Classical", "Electronic", 
        "Hip Hop", "R&B", "Country", "Metal", "Indie"
    };

    public ObservableCollection<string> FilterGenres { get; } = new()
    {
        "Todos", "Rock", "Pop", "Jazz", "Classical", "Electronic", 
        "Hip Hop", "R&B", "Country", "Metal", "Indie"
    };

    public UpHighViewModel(IUpHighService upHighService, IMusicLibraryService libraryService)
    {
        _upHighService = upHighService;
        _libraryService = libraryService;
        
        _ = LoadAlbumsAsync();
        _ = LoadPublicReviewsAsync();
        _ = LoadMyReviewsAsync();
    }

    [RelayCommand]
    private async Task LoadAlbumsAsync()
    {
        var albums = await _libraryService.GetAlbumsAsync();
        Albums = new ObservableCollection<Album>(albums);
    }

    [RelayCommand]
    private async Task LoadPublicReviewsAsync()
    {
        IsLoading = true;
        
        try
        {
            var genre = SelectedFilterGenre == "Todos" ? null : SelectedFilterGenre;
            var result = await _upHighService.GetPublicReviewsAsync(genre);
            
            if (result.Success && result.Data != null)
            {
                PublicReviews = new ObservableCollection<AlbumReview>(result.Data);
                
                if (!string.IsNullOrEmpty(SearchQuery))
                {
                    var filtered = result.Data.Where(r => 
                        r.AlbumName.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase) ||
                        r.Artist.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase) ||
                        r.ReviewText.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                    PublicReviews = new ObservableCollection<AlbumReview>(filtered);
                }
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task LoadMyReviewsAsync()
    {
        IsLoading = true;
        
        try
        {
            var result = await _upHighService.GetMyReviewsAsync();
            
            if (result.Success && result.Data != null)
            {
                MyReviews = new ObservableCollection<AlbumReview>(result.Data);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task PublishReviewAsync()
    {
        if (SelectedAlbum == null || string.IsNullOrWhiteSpace(ReviewText))
            return;

        IsPublishing = true;

        try
        {
            var review = new AlbumReview
            {
                AlbumName = SelectedAlbum.Name,
                Artist = SelectedAlbum.Artist,
                Rating = Rating,
                Genre = SelectedGenre,
                ReviewText = ReviewText,
                AlbumArtUrl = SelectedAlbum.ArtworkPath,
                CreatedAt = System.DateTime.Now
            };

            var result = await _upHighService.PublishReviewAsync(review);
            
            if (result.Success)
            {
                // Limpiar formulario
                SelectedAlbum = null;
                Rating = 3;
                ReviewText = string.Empty;
                
                // Recargar reseñas
                await LoadMyReviewsAsync();
                await LoadPublicReviewsAsync();
            }
            else
            {
                // TODO: Mostrar error
            }
        }
        finally
        {
            IsPublishing = false;
        }
    }

    [RelayCommand]
    private async Task DeleteReviewAsync(AlbumReview review)
    {
        var result = await _upHighService.DeleteReviewAsync(review.Id);
        
        if (result.Success)
        {
            await LoadMyReviewsAsync();
        }
        else
        {
            // TODO: Mostrar error
        }
    }

    [RelayCommand]
    private void SelectAlbum(Album album)
    {
        SelectedAlbum = album;
    }

    [RelayCommand]
    private async Task SearchReviewsAsync()
    {
        await LoadPublicReviewsAsync();
    }

    partial void OnSelectedFilterGenreChanged(string value)
    {
        _ = LoadPublicReviewsAsync();
    }

    partial void OnSearchQueryChanged(string value)
    {
        _ = LoadPublicReviewsAsync();
    }
}