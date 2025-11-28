using PoGroove.Desktop.Models;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class UpHighService : IUpHighService
{
    private readonly HttpClient _httpClient;

    public UpHighService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiResponse<AlbumReview>> PublishReviewAsync(AlbumReview review)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("up-high/reviews", review);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AlbumReview>>();
                return result ?? new ApiResponse<AlbumReview> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<AlbumReview> 
            { 
                Success = false, 
                Message = "Error al publicar reseña" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<AlbumReview> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<List<AlbumReview>>> GetMyReviewsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("up-high/my-reviews");
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<AlbumReview>>>();
                return result ?? new ApiResponse<List<AlbumReview>> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<List<AlbumReview>> 
            { 
                Success = false, 
                Message = "Error al cargar reseñas" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<AlbumReview>> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<List<AlbumReview>>> GetPublicReviewsAsync(string? genre = null)
    {
        try
        {
            var url = "up-high/reviews";
            if (!string.IsNullOrEmpty(genre))
            {
                url += $"?genre={genre}";
            }

            var response = await _httpClient.GetAsync(url);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<List<AlbumReview>>>();
                return result ?? new ApiResponse<List<AlbumReview>> 
                { 
                    Success = false, 
                    Message = "Error desconocido" 
                };
            }

            return new ApiResponse<List<AlbumReview>> 
            { 
                Success = false, 
                Message = "Error al cargar reseñas públicas" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<List<AlbumReview>> 
            { 
                Success = false, 
                Message = ex.Message 
            };
        }
    }

    public async Task<ApiResponse<bool>> DeleteReviewAsync(int reviewId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"up-high/reviews/{reviewId}");
            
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
                Message = "Error al eliminar reseña" 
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