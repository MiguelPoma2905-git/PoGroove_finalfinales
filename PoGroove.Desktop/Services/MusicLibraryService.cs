using PoGroove.Desktop.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class MusicLibraryService : IMusicLibraryService
{
    private readonly List<Album> _albums = new();
    private readonly List<Track> _tracks = new();

    public Task<List<Album>> GetAlbumsAsync()
    {
        return Task.FromResult(_albums);
    }

    public Task<List<Track>> GetTracksAsync(int albumId)
    {
        var tracks = _tracks.Where(t => t.AlbumId == albumId).ToList();
        return Task.FromResult(tracks);
    }

    public Task<List<Album>> SearchAsync(string query)
    {
        var results = _albums
            .Where(a => a.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                       a.Artist.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(results);
    }

    public async Task ScanFolderAsync(string folderPath)
    {
        await Task.Run(() =>
        {
            var supportedExtensions = new[] { ".mp3", ".flac", ".wav" };
            var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(f => supportedExtensions.Contains(Path.GetExtension(f).ToLower()))
                .ToList();

            foreach (var file in files)
            {
                try
                {
                    var tagFile = TagLib.File.Create(file);
                    
                    var albumName = tagFile.Tag.Album ?? "Unknown Album";
                    var artistName = tagFile.Tag.FirstPerformer ?? "Unknown Artist";

                    var album = _albums.FirstOrDefault(a => 
                        a.Name == albumName && a.Artist == artistName);

                    if (album == null)
                    {
                        album = new Album
                        {
                            Id = _albums.Count + 1,
                            Name = albumName,
                            Artist = artistName,
                            Year = (int)(tagFile.Tag.Year > 0 ? tagFile.Tag.Year : 0),
                            ArtworkPath = ExtractAlbumArt(tagFile)
                        };
                        _albums.Add(album);
                    }

                    var track = new Track
                    {
                        Id = _tracks.Count + 1,
                        AlbumId = album.Id,
                        Title = tagFile.Tag.Title ?? Path.GetFileNameWithoutExtension(file),
                        Artist = artistName,
                        Album = albumName,
                        Duration = tagFile.Properties.Duration.TotalSeconds,
                        TrackNumber = (int)tagFile.Tag.Track,
                        FilePath = file,
                        Format = Path.GetExtension(file).TrimStart('.')
                    };

                    _tracks.Add(track);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error scanning {file}: {ex.Message}");
                }
            }
        });
    }

    public Task UpdateMetadataAsync(Track track)
    {
        return Task.CompletedTask;
    }

    public Task<Track?> GetTrackByFilePathAsync(string filePath)
    {
        var track = _tracks.FirstOrDefault(t => string.Equals(t.FilePath, filePath, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(track);
    }

    private string? ExtractAlbumArt(TagLib.File tagFile)
    {
        var pictures = tagFile.Tag.Pictures;

        if (pictures.Length > 0)
        {
            var picture = pictures[0];
            var tempPath = Path.Combine(Path.GetTempPath(), $"album_{Guid.NewGuid()}.jpg");

            try
            {
                File.WriteAllBytes(tempPath, picture.Data.Data);
                return tempPath;
            }
            catch
            {
                // ignore and try folder images
            }
        }

        // Fallback: search for common image files in the same folder as the audio file
        try
        {
            var filePath = tagFile.Name;
            if (!string.IsNullOrEmpty(filePath))
            {
                var dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    var candidates = new[] { "cover.jpg", "cover.png", "folder.jpg", "folder.png", "front.jpg", "front.png" };
                    foreach (var cand in candidates)
                    {
                        var p = Path.Combine(dir, cand);
                        if (File.Exists(p))
                        {
                            // copy to temp to avoid locking original
                            var temp = Path.Combine(Path.GetTempPath(), $"album_{Guid.NewGuid()}{Path.GetExtension(p)}");
                            File.Copy(p, temp, true);
                            return temp;
                        }
                    }

                    // if none of the common names, try any image file in folder
                    var imgs = Directory.GetFiles(dir).Where(f => {
                        var ext = Path.GetExtension(f).ToLowerInvariant();
                        return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
                    }).ToList();

                    if (imgs.Count > 0)
                    {
                        var p = imgs[0];
                        var temp = Path.Combine(Path.GetTempPath(), $"album_{Guid.NewGuid()}{Path.GetExtension(p)}");
                        File.Copy(p, temp, true);
                        return temp;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ [MusicLibraryService] ExtractAlbumArt fallback error: {ex.Message}");
        }

        return null;
    }
}