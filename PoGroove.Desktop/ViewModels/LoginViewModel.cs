using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Services;
using System;
using System.Threading.Tasks;

namespace PoGroove.Desktop.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _otpCode = string.Empty;

    [ObservableProperty]
    private bool _isOtpStage;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _rememberMe;

    public LoginViewModel(IAuthService authService, INavigationService navigationService)
    {
        _authService = authService;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Por favor completa todos los campos";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var result = await _authService.LoginAsync(Email, Password);
            
            if (result.Success)
            {
                IsOtpStage = true;
                ErrorMessage = string.Empty;
            }
            else
            {
                ErrorMessage = result.Message ?? "Error al iniciar sesión";
            }
        }
        catch (System.Exception ex)
        {
            ErrorMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task VerifyOtpAsync()
    {
        if (string.IsNullOrWhiteSpace(OtpCode) || OtpCode.Length != 6)
        {
            ErrorMessage = "El código OTP debe tener 6 dígitos";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            Console.WriteLine("🔐 [LoginViewModel] VerifyOtpAsync: Starting OTP verification...");
            var result = await _authService.VerifyOtpAsync(Email, OtpCode);
            
            Console.WriteLine($"🔐 [LoginViewModel] VerifyOtpAsync: Result received - Success: {result.Success}");
            
            if (result.Success)
            {
                Console.WriteLine("✅ [LoginViewModel] OTP verification success, attempting navigation to LibraryViewModel...");
                try
                {
                    _navigationService.NavigateTo<LibraryViewModel>();
                    Console.WriteLine("✅ [LoginViewModel] Navigation to LibraryViewModel successful!");
                }
                catch (System.Exception navEx)
                {
                    Console.WriteLine($"❌ [LoginViewModel] Navigation error: {navEx.Message}");
                    Console.WriteLine($"Stack trace: {navEx.StackTrace}");
                    ErrorMessage = $"Error en navegación: {navEx.Message}";
                    throw;
                }
            }
            else
            {
                ErrorMessage = result.Message ?? "Código OTP inválido";
                Console.WriteLine($"❌ [LoginViewModel] OTP verification failed: {ErrorMessage}");
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"❌ [LoginViewModel] VerifyOtpAsync exception: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            ErrorMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void NavigateToRegister()
    {
        _navigationService.NavigateTo<RegisterViewModel>();
    }

    [RelayCommand]
    private void GuestMode()
    {
        _navigationService.NavigateTo<LibraryViewModel>();
    }
}