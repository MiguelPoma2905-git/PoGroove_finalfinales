using PoGroove.Desktop.Models;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IApiService
{
    Task<ApiResponse<string>> LoginAsync(string email, string password);
    Task<ApiResponse<string>> RegisterAsync(string username, string email, string password);
    Task<ApiResponse<string>> VerifyOtpAsync(string email, string code);
    Task<User?> GetCurrentUserAsync();
    void SetAuthToken(string token);
    void ClearAuthToken();
    Task InitializeAsync();
}