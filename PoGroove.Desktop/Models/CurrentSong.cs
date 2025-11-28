using CommunityToolkit.Mvvm.ComponentModel;

namespace PoGroove.Desktop.Models;

public partial class CurrentSong : ObservableObject
{
    [ObservableProperty]
    private string _title = "No hay canción seleccionada";

    [ObservableProperty]
    private string _artist = "Artista";

    [ObservableProperty]
    private string _album = "Álbum";

    [ObservableProperty]
    private string _albumArt = "/Assets/default-album.png";

    [ObservableProperty]
    private double _duration;

    [ObservableProperty]
    private bool _isPlaying;
}