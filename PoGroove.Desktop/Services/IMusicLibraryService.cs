using PoGroove.Desktop.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IMusicLibraryService
{
    Task<List<Album>> GetAlbumsAsync();
    Task<List<Track>> GetTracksAsync(int albumId);
    Task<List<Album>> SearchAsync(string query);
    Task ScanFolderAsync(string folderPath);
    Task UpdateMetadataAsync(Track track);
    Task<Track?> GetTrackByFilePathAsync(string filePath);
}