using PoGroove.Desktop.Models;
using System;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class AuthService : IAuthService
{
    private readonly IApiService _apiService;
    private readonly INotificationService _notificationService;
    private User? _currentUser;
    public event Action<User?>? UserChanged;

    public bool IsAuthenticated => _currentUser != null;

    public AuthService(IApiService apiService, INotificationService notificationService)
    {
        _apiService = apiService;
        _notificationService = notificationService;
    }

    public async Task<ApiResponse<string>> LoginAsync(string email, string password)
    {
        return await _apiService.LoginAsync(email, password);
    }

    public async Task<ApiResponse<string>> RegisterAsync(string username, string email, string password)
    {
        return await _apiService.RegisterAsync(username, email, password);
    }

    public async Task<ApiResponse<string>> VerifyOtpAsync(string email, string code)
    {
        var result = await _apiService.VerifyOtpAsync(email, code);
        
        if (result.Success)
        {
            _currentUser = await _apiService.GetCurrentUserAsync();
            Console.WriteLine($"🔐 [AuthService] VerifyOtpAsync - result.Success: {result.Success}, currentUser: {_currentUser?.Email ?? "null"}");
            try
            {
                UserChanged?.Invoke(_currentUser);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ [AuthService] Error raising UserChanged: {ex.Message}");
            }

            try
            {
                var name = _currentUser?.Username ?? email;
                _notificationService?.Show($"Bienvenido, {name}!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ [AuthService] Error sending notification: {ex.Message}");
            }
        }

        return result;
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        if (_currentUser == null)
        {
            _currentUser = await _apiService.GetCurrentUserAsync();
        }

        return _currentUser;
    }

    public async Task LogoutAsync()
    {
        _currentUser = null;
        _apiService.ClearAuthToken();
        await Task.CompletedTask;
    }
}