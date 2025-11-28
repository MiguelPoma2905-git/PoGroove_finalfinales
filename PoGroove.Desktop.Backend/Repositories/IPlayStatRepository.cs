using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public interface IPlayStatRepository : IRepository<PlayStat>
    {
        Task<IEnumerable<PlayStat>> GetByUserIdAsync(int userId, DateTime? fromDate = null, DateTime? toDate = null);
        Task<IEnumerable<PlayStat>> GetByMusicFileIdAsync(int musicFileId);
        Task<Dictionary<string, int>> GetPlayCountsByAlbumAsync(int userId);
        Task<Dictionary<string, int>> GetPlayCountsByArtistAsync(int userId);
        Task<TimeSpan> GetTotalListeningTimeAsync(int userId);
        Task<IEnumerable<MusicFile>> GetMostPlayedTracksAsync(int userId, int limit = 10);
    }
}