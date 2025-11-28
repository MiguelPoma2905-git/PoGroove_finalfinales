using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public interface IMusicFileRepository : IRepository<MusicFile>
    {
        Task<IEnumerable<MusicFile>> GetByUserIdAsync(int userId);
        Task<MusicFile?> GetByFilePathAsync(int userId, string filePath);
        Task<IEnumerable<MusicFile>> GetByAlbumAsync(int userId, string album);
        Task<IEnumerable<MusicFile>> GetByArtistAsync(int userId, string artist);
        Task<IEnumerable<MusicFile>> SearchAsync(int userId, string searchTerm);
        Task<bool> FileExistsAsync(int userId, string filePath);
    }
}