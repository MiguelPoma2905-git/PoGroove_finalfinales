using System;

namespace PoGroove.Desktop.Models;

public class AlbumReview
{
    public int Id { get; set; }
    public string AlbumName { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Genre { get; set; } = string.Empty;
    public string ReviewText { get; set; } = string.Empty;
    public string? AlbumArtUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}