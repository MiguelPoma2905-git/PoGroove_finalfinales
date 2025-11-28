using PoGroove.Desktop.Models;
using System;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IAuthService
{
    Task<ApiResponse<string>> LoginAsync(string email, string password);
    Task<ApiResponse<string>> RegisterAsync(string username, string email, string password);
    Task<ApiResponse<string>> VerifyOtpAsync(string email, string code);
    Task<User?> GetCurrentUserAsync();
    Task LogoutAsync();
    bool IsAuthenticated { get; }
    event Action<User?>? UserChanged;
}