using CommunityToolkit.Mvvm.ComponentModel;

namespace PoGroove.Desktop.Models;

public partial class CurrentPlaybackState : ObservableObject
{
    [ObservableProperty]
    private string _trackTitle = string.Empty;

    [ObservableProperty]
    private string _artist = string.Empty;

    [ObservableProperty]
    private string _album = string.Empty;

    [ObservableProperty]
    private bool _isPlaying;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private double _duration;

    [ObservableProperty]
    private int _volume;
}