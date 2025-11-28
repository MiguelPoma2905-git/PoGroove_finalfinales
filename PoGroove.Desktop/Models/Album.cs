namespace PoGroove.Desktop.Models;

public class Album
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public int Year { get; set; }
    public string? ArtworkPath { get; set; }
    public int TrackCount { get; set; }
    public double TotalDuration { get; set; }
}