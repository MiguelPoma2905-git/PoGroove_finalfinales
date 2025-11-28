using TagLib;
using NAudio.Wave;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Services.Audio
{
    public interface IAudioMetadataService
    {
        Task<MusicFile> ExtractMetadataAsync(string filePath, int userId);
        byte[]? ExtractAlbumArt(string filePath);
        Task<bool> UpdateMetadataAsync(string filePath, MusicFile metadata);
    }

    public class AudioMetadataService : IAudioMetadataService
    {
        private readonly ILogger<AudioMetadataService> _logger;

        public AudioMetadataService(ILogger<AudioMetadataService> logger)
        {
            _logger = logger;
        }

        public async Task<MusicFile> ExtractMetadataAsync(string filePath, int userId)
        {
            return await Task.Run(() => // ← Agregar Task.Run para operaciones CPU-bound
            {
                try
                {
                    using var file = TagLib.File.Create(filePath);
                    var fileInfo = new FileInfo(filePath);

                    // Get audio properties using NAudio for more accurate duration
                    TimeSpan duration;
                    int? bitrate = null;
                    int? sampleRate = null;

                    try
                    {
                        using var audioFile = new AudioFileReader(filePath);
                        duration = audioFile.TotalTime;
                        bitrate = audioFile.WaveFormat.AverageBytesPerSecond * 8 / 1000; // Convert to kbps
                        sampleRate = audioFile.WaveFormat.SampleRate;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Could not read audio properties for {FilePath}, using TagLib duration", filePath);
                        duration = file.Properties.Duration;
                    }

                    var musicFile = new MusicFile
                    {
                        UserId = userId,
                        FilePath = filePath,
                        FileName = Path.GetFileName(filePath),
                        FileFormat = Path.GetExtension(filePath).ToLowerInvariant(),
                        FileSize = fileInfo.Length,
                        Duration = duration,
                        Title = file.Tag.Title ?? Path.GetFileNameWithoutExtension(filePath),
                        Artist = file.Tag.FirstPerformer ?? "Artista Desconocido",
                        Album = file.Tag.Album ?? "Álbum Desconocido",
                        TrackNumber = (int?)file.Tag.Track,
                        Year = (int?)file.Tag.Year,
                        Genre = file.Tag.FirstGenre ?? "Desconocido",
                        Bitrate = bitrate,
                        SampleRate = sampleRate,
                        AlbumArt = ExtractAlbumArtBytes(file)
                    };

                    _logger.LogInformation("Metadata extracted for {FileName}", musicFile.FileName);
                    return musicFile;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error extracting metadata from {FilePath}", filePath);
                    throw new InvalidOperationException($"No se pudo extraer metadatos del archivo: {Path.GetFileName(filePath)}", ex);
                }
            });
        }

        public byte[]? ExtractAlbumArt(string filePath)
        {
            try
            {
                using var file = TagLib.File.Create(filePath);
                return ExtractAlbumArtBytes(file);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not extract album art from {FilePath}", filePath);
                return null;
            }
        }

        private byte[]? ExtractAlbumArtBytes(TagLib.File file)
        {
            try
            {
                var pictures = file.Tag.Pictures;
                if (pictures != null && pictures.Length > 0)
                {
                    var picture = pictures[0];
                    return picture.Data.Data;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not extract album art bytes");
            }

            return null;
        }

        public async Task<bool> UpdateMetadataAsync(string filePath, MusicFile metadata)
        {
            return await Task.Run(() => // ← Agregar Task.Run para operaciones CPU-bound
            {
                try
                {
                    using var file = TagLib.File.Create(filePath);

                    // Update basic metadata
                    file.Tag.Title = metadata.Title;
                    file.Tag.Album = metadata.Album;
                    file.Tag.Performers = new[] { metadata.Artist };
                    file.Tag.Track = (uint)(metadata.TrackNumber ?? 0);
                    file.Tag.Year = (uint)(metadata.Year ?? 0);
                    file.Tag.Genres = new[] { metadata.Genre };

                    // Save changes
                    file.Save();
                    
                    _logger.LogInformation("Metadata updated for {FilePath}", filePath);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating metadata for {FilePath}", filePath);
                    return false;
                }
            });
        }
    }
}