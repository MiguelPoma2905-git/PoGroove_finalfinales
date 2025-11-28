using Microsoft.EntityFrameworkCore;
using PoGroove.Desktop.Backend.Data;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public class AlbumReviewRepository : BaseRepository<AlbumReview>, IAlbumReviewRepository
    {
        public AlbumReviewRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AlbumReview>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Include(ar => ar.User)
                .Where(ar => ar.UserId == userId && ar.IsActive)
                .OrderByDescending(ar => ar.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AlbumReview>> GetPublishedReviewsAsync()
        {
            return await _dbSet
                .Include(ar => ar.User)
                .Where(ar => ar.IsPublished && ar.IsActive)
                .OrderByDescending(ar => ar.PublishedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AlbumReview>> GetByGenreAsync(string genre)
        {
            return await _dbSet
                .Include(ar => ar.User)
                .Where(ar => ar.Genre.ToLower() == genre.ToLower() && 
                            ar.IsPublished && ar.IsActive)
                .OrderByDescending(ar => ar.Rating)
                .ThenByDescending(ar => ar.PublishedAt)
                .ToListAsync();
        }

        public async Task<AlbumReview?> GetByAlbumAndArtistAsync(int userId, string album, string artist)
        {
            return await _dbSet
                .FirstOrDefaultAsync(ar => ar.UserId == userId && 
                                         ar.AlbumName.ToLower() == album.ToLower() && 
                                         ar.Artist.ToLower() == artist.ToLower() && 
                                         ar.IsActive);
        }

        public async Task<IEnumerable<AlbumReview>> SearchAsync(string searchTerm)
        {
            var term = searchTerm.ToLower();
            return await _dbSet
                .Include(ar => ar.User)
                .Where(ar => ar.IsPublished && ar.IsActive &&
                           (ar.AlbumName.ToLower().Contains(term) ||
                            ar.Artist.ToLower().Contains(term) ||
                            ar.Genre.ToLower().Contains(term) ||
                            ar.ReviewText.ToLower().Contains(term)))
                .OrderByDescending(ar => ar.Rating)
                .ThenByDescending(ar => ar.PublishedAt)
                .ToListAsync();
        }
    }
}