using PoGroove.Desktop.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IUpHighService
{
    Task<ApiResponse<AlbumReview>> PublishReviewAsync(AlbumReview review);
    Task<ApiResponse<List<AlbumReview>>> GetMyReviewsAsync();
    Task<ApiResponse<List<AlbumReview>>> GetPublicReviewsAsync(string? genre = null);
    Task<ApiResponse<bool>> DeleteReviewAsync(int reviewId);
}