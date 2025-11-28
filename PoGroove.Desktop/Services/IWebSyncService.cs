using PoGroove.Desktop.Models;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IWebSyncService
{
    Task<ApiResponse<bool>> SyncListeningStatsAsync(UserStats stats);
    Task<ApiResponse<UserStats>> GetWebStatsAsync();
    Task<ApiResponse<bool>> SyncPlaybackStateAsync(CurrentPlaybackState state);
    Task<ApiResponse<bool>> UploadLibraryAsync();
}