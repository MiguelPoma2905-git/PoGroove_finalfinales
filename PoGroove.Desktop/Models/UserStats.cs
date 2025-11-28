using System.Collections.Generic;

namespace PoGroove.Desktop.Models;

public class UserStats
{
    public int TotalPlays { get; set; }
    public int UniqueTracks { get; set; }
    public int TotalListeningSeconds { get; set; }
    public List<TrackStat> TopTracks { get; set; } = new();
    public List<AlbumStat> TopAlbums { get; set; } = new();
}

public class TrackStat
{
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public int PlayCount { get; set; }
}

public class AlbumStat
{
    public string Name { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public int PlayCount { get; set; }
}