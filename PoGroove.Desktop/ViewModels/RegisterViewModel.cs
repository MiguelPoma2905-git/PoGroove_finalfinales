using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Services;
using System.Linq;
using System.Threading.Tasks;

namespace PoGroove.Desktop.ViewModels;

public partial class RegisterViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _username = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _confirmPassword = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _passwordStrength = string.Empty;

    public RegisterViewModel(IAuthService authService, INavigationService navigationService)
    {
        _authService = authService;
        _navigationService = navigationService;
    }

    partial void OnPasswordChanged(string value)
    {
        ValidatePasswordStrength(value);
    }

    private void ValidatePasswordStrength(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            PasswordStrength = string.Empty;
            return;
        }

        var hasUpper = password.Any(char.IsUpper);
        var hasLower = password.Any(char.IsLower);
        var hasDigit = password.Any(char.IsDigit);
        var hasSymbol = password.Any(c => !char.IsLetterOrDigit(c));
        var isLongEnough = password.Length >= 8;

        var strength = 0;
        if (hasUpper) strength++;
        if (hasLower) strength++;
        if (hasDigit) strength++;
        if (hasSymbol) strength++;
        if (isLongEnough) strength++;

        PasswordStrength = strength switch
        {
            <= 2 => "Débil",
            3 => "Media",
            4 => "Fuerte",
            5 => "Muy Fuerte",
            _ => string.Empty
        };
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Username) || 
            string.IsNullOrWhiteSpace(Email) || 
            string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Por favor completa todos los campos";
            return;
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Las contraseñas no coinciden";
            return;
        }

        if (Password.Length < 8)
        {
            ErrorMessage = "La contraseña debe tener al menos 8 caracteres";
            return;
        }

        if (!Password.Any(char.IsUpper) || !Password.Any(char.IsLower) || 
            !Password.Any(char.IsDigit) || !Password.Any(c => !char.IsLetterOrDigit(c)))
        {
            ErrorMessage = "La contraseña debe contener mayúsculas, minúsculas, números y símbolos";
            return;
        }

        IsLoading = true;

        try
        {
            var result = await _authService.RegisterAsync(Username, Email, Password);
            
            if (result.Success)
            {
                _navigationService.NavigateTo<LoginViewModel>();
            }
            else
            {
                ErrorMessage = result.Message ?? "Error al registrar usuario";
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
    private void NavigateToLogin() => _navigationService.NavigateTo<LoginViewModel>();
}