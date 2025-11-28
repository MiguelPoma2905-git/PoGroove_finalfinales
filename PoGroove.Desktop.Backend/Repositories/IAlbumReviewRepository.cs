using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public interface IAlbumReviewRepository : IRepository<AlbumReview>
    {
        Task<IEnumerable<AlbumReview>> GetByUserIdAsync(int userId);
        Task<IEnumerable<AlbumReview>> GetPublishedReviewsAsync();
        Task<IEnumerable<AlbumReview>> GetByGenreAsync(string genre);
        Task<AlbumReview?> GetByAlbumAndArtistAsync(int userId, string album, string artist);
        Task<IEnumerable<AlbumReview>> SearchAsync(string searchTerm);
    }
}