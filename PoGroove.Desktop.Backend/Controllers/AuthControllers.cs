using Microsoft.AspNetCore.Mvc;
using PoGroove.Desktop.Backend.DTOs.Auth;
using PoGroove.Desktop.Backend.Services;

namespace PoGroove.Desktop.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
        {
            try
            {
                _logger.LogInformation("Register attempt for user: {Username}", request.Username);

                var result = await _authService.RegisterAsync(
                    request.Username,
                    request.Email,
                    request.Password
                );

                if (result.success)
                {
                    var response = new RegisterResponse
                    {
                        Success = true,
                        Message = result.message,
                        User = result.user != null ? new UserDto
                        {
                            Id = result.user.Id,
                            Username = result.user.Username,
                            Email = result.user.Email,
                            CreatedAt = result.user.CreatedAt
                        } : null
                    };

                    return Ok(response);
                }
                else
                {
                    return BadRequest(new RegisterResponse
                    {
                        Success = false,
                        Message = result.message
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for user: {Username}", request.Username);
                return StatusCode(500, new RegisterResponse
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }

[HttpPost("login")]
public async Task<ActionResult<ApiResponse>> Login(LoginRequest request)
{
    try
    {
        _logger.LogInformation("Login attempt for email: {Email}", request.Email);

        var result = await _authService.LoginAsync(request.Email, request.Password);

        var response = new ApiResponse
        {
            Success = result.success,
            Message = result.message
        };

        if (result.success)
        {
            // ✅ SIEMPRE mostrar el OTP en desarrollo
            response.Data = new { OtpCode = result.otpCode };
            _logger.LogInformation("🔐 OTP CODE for {Email}: {OtpCode}", request.Email, result.otpCode);
        }

        if (result.success)
        {
            return Ok(response);
        }
        else
        {
            return BadRequest(response);
        }
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
        return StatusCode(500, new ApiResponse
        {
            Success = false,
            Message = "Error interno del servidor"
        });
    }
}
        [HttpPost("verify-otp")]
        public async Task<ActionResult<AuthResponse>> VerifyOtp(VerifyOtpRequest request)
        {
            try
            {
                _logger.LogInformation("OTP verification attempt for email: {Email}, provided OTP: {ProvidedOtp}", request.Email, request.OtpCode);

                var result = await _authService.VerifyOtpAsync(request.Email, request.OtpCode);

                if (result.success)
                {
                    var response = new AuthResponse
                    {
                        Success = true,
                        Message = result.message,
                        Token = result.token,
                        User = result.user != null ? new UserDto
                        {
                            Id = result.user.Id,
                            Username = result.user.Username,
                            Email = result.user.Email,
                            CreatedAt = result.user.CreatedAt
                        } : null
                    };

                    return Ok(response);
                }
                else
                {
                    return BadRequest(new AuthResponse
                    {
                        Success = false,
                        Message = result.message
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during OTP verification for email: {Email}", request.Email);
                return StatusCode(500, new AuthResponse
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }
        }
    }

    // Clases para respuestas
    public class ApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }

    public class RegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }

    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public UserDto? User { get; set; }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
    // Agregar estos DTOs que faltan:
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginRequest  
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}