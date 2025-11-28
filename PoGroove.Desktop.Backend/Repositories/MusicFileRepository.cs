using Microsoft.EntityFrameworkCore;
using PoGroove.Desktop.Backend.Data;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public class MusicFileRepository : BaseRepository<MusicFile>, IMusicFileRepository
    {
        public MusicFileRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MusicFile>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(mf => mf.UserId == userId && mf.IsActive)
                .OrderBy(mf => mf.Artist)
                .ThenBy(mf => mf.Album)
                .ThenBy(mf => mf.TrackNumber)
                .ToListAsync();
        }

        public async Task<MusicFile?> GetByFilePathAsync(int userId, string filePath)
        {
            return await _dbSet
                .FirstOrDefaultAsync(mf => mf.UserId == userId && 
                                         mf.FilePath == filePath && 
                                         mf.IsActive);
        }

        public async Task<IEnumerable<MusicFile>> GetByAlbumAsync(int userId, string album)
        {
            return await _dbSet
                .Where(mf => mf.UserId == userId && 
                            mf.Album.ToLower() == album.ToLower() && 
                            mf.IsActive)
                .OrderBy(mf => mf.TrackNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<MusicFile>> GetByArtistAsync(int userId, string artist)
        {
            return await _dbSet
                .Where(mf => mf.UserId == userId && 
                            mf.Artist.ToLower() == artist.ToLower() && 
                            mf.IsActive)
                .OrderBy(mf => mf.Album)
                .ThenBy(mf => mf.TrackNumber)
                .ToListAsync();
        }

        public async Task<IEnumerable<MusicFile>> SearchAsync(int userId, string searchTerm)
        {
            var term = searchTerm.ToLower();
            return await _dbSet
                .Where(mf => mf.UserId == userId && mf.IsActive &&
                           (mf.Title.ToLower().Contains(term) ||
                            mf.Artist.ToLower().Contains(term) ||
                            mf.Album.ToLower().Contains(term) ||
                            mf.Genre.ToLower().Contains(term)))
                .OrderBy(mf => mf.Artist)
                .ThenBy(mf => mf.Album)
                .ThenBy(mf => mf.TrackNumber)
                .ToListAsync();
        }

        public async Task<bool> FileExistsAsync(int userId, string filePath)
        {
            return await _dbSet
                .AnyAsync(mf => mf.UserId == userId && 
                               mf.FilePath == filePath && 
                               mf.IsActive);
        }
    }
}