using PoGroove.Desktop.Models;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class WebSyncService : IWebSyncService
{
    private readonly HttpClient _httpClient;

    public WebSyncService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<bool>> SyncListeningStatsAsync(UserStats stats)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("sync/stats", stats);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return result ?? new ApiResponse<bool> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Error al sincronizar estadísticas" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<UserStats>> GetWebStatsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("sync/stats");
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserStats>>();
                return result ?? new ApiResponse<UserStats> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<UserStats> 
            { 
                Success = false, 
                Message = "Error al cargar estadísticas web" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<UserStats> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<bool>> SyncPlaybackStateAsync(CurrentPlaybackState state)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("sync/playback", state);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return result ?? new ApiResponse<bool> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Error al sincronizar estado de reproducción" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<bool>> UploadLibraryAsync()
    {
        try
        {
            var response = await _httpClient.PostAsync("sync/library", null);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return result ?? new ApiResponse<bool> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = "Error al subir biblioteca" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<bool> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }
}