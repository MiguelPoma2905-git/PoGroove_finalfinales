using Microsoft.EntityFrameworkCore;
using PoGroove.Desktop.Backend.Data;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public class PlayStatRepository : BaseRepository<PlayStat>, IPlayStatRepository
    {
        public PlayStatRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<PlayStat>> GetByUserIdAsync(int userId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _dbSet
                .Include(ps => ps.MusicFile)
                .Where(ps => ps.UserId == userId && ps.IsActive);

            if (fromDate.HasValue)
                query = query.Where(ps => ps.PlayedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(ps => ps.PlayedAt <= toDate.Value);

            return await query
                .OrderByDescending(ps => ps.PlayedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PlayStat>> GetByMusicFileIdAsync(int musicFileId)
        {
            return await _dbSet
                .Where(ps => ps.MusicFileId == musicFileId && ps.IsActive)
                .OrderByDescending(ps => ps.PlayedAt)
                .ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetPlayCountsByAlbumAsync(int userId)
        {
            var result = await _dbSet
                .Include(ps => ps.MusicFile)
                .Where(ps => ps.UserId == userId && ps.IsActive)
                .GroupBy(ps => ps.MusicFile.Album)
                .Select(g => new { Album = g.Key, Count = g.Count() })
                .ToListAsync();

            return result.ToDictionary(x => x.Album, x => x.Count);
        }

        public async Task<Dictionary<string, int>> GetPlayCountsByArtistAsync(int userId)
        {
            var result = await _dbSet
                .Include(ps => ps.MusicFile)
                .Where(ps => ps.UserId == userId && ps.IsActive)
                .GroupBy(ps => ps.MusicFile.Artist)
                .Select(g => new { Artist = g.Key, Count = g.Count() })
                .ToListAsync();

            return result.ToDictionary(x => x.Artist, x => x.Count);
        }

        public async Task<TimeSpan> GetTotalListeningTimeAsync(int userId)
        {
            var totalSeconds = await _dbSet
                .Where(ps => ps.UserId == userId && ps.IsActive)
                .SumAsync(ps => ps.PlayDuration.TotalSeconds);

            return TimeSpan.FromSeconds(totalSeconds);
        }

        public async Task<IEnumerable<MusicFile>> GetMostPlayedTracksAsync(int userId, int limit = 10)
        {
            return await _dbSet
                .Include(ps => ps.MusicFile)
                .Where(ps => ps.UserId == userId && ps.IsActive)
                .GroupBy(ps => ps.MusicFile)
                .Select(g => new { MusicFile = g.Key, PlayCount = g.Count() })
                .OrderByDescending(x => x.PlayCount)
                .Take(limit)
                .Select(x => x.MusicFile)
                .ToListAsync();
        }
    }
}