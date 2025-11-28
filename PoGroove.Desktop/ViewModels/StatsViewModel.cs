using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace PoGroove.Desktop.ViewModels;

public partial class StatsViewModel : ViewModelBase
{
    private readonly IPlayStatService _playStatService;

    [ObservableProperty]
    private ObservableCollection<TrackStat> _topTracks = new();

    [ObservableProperty]
    private ObservableCollection<AlbumStat> _topAlbums = new();

    [ObservableProperty]
    private int _totalPlays;

    [ObservableProperty]
    private string _totalListeningTime = "0h 0m";

    [ObservableProperty]
    private int _uniqueTracks;

    [ObservableProperty]
    private string _selectedPeriod = "All Time";

    public ObservableCollection<string> Periods { get; } = new()
    {
        "Last 7 Days", "Last 30 Days", "Last 3 Months", "Last Year", "All Time"
    };

    public StatsViewModel(IPlayStatService playStatService)
    {
        _playStatService = playStatService;
        _ = LoadStatsAsync();
    }

    [RelayCommand]
    private async Task LoadStatsAsync()
    {
        var stats = await _playStatService.GetStatsAsync(SelectedPeriod);
        
        TopTracks = new ObservableCollection<TrackStat>(stats.TopTracks);
        TopAlbums = new ObservableCollection<AlbumStat>(stats.TopAlbums);
        TotalPlays = stats.TotalPlays;
        TotalListeningTime = FormatTime(stats.TotalListeningSeconds);
        UniqueTracks = stats.UniqueTracks;
    }

    [RelayCommand]
    private Task ExportStatsAsync()
    {
        // TODO: Exportar estadísticas
        return Task.CompletedTask;
    }

    [RelayCommand]
    private Task SyncWithWebAsync()
    {
        // TODO: Sincronizar con perfil web
        return Task.CompletedTask;
    }

    partial void OnSelectedPeriodChanged(string value)
    {
        _ = LoadStatsAsync();
    }

    private string FormatTime(int seconds)
    {
        var hours = seconds / 3600;
        var minutes = (seconds % 3600) / 60;
        return $"{hours}h {minutes}m";
    }
}