using PoGroove.Desktop.Backend.Models;
using PoGroove.Desktop.Backend.Repositories;
using PoGroove.Desktop.Backend.Services.Email;
using PoGroove.Desktop.Backend.Services.Security;
using PoGroove.Desktop.Backend.Utilities;

namespace PoGroove.Desktop.Backend.Services
{
    public interface IAuthService
    {
        Task<(bool success, string message, User? user)> RegisterAsync(string username, string email, string password);
        Task<(bool success, string message, string? otpCode)> LoginAsync(string email, string password);
        Task<(bool success, string message, User? user, string? token)> VerifyOtpAsync(string email, string otpCode);
    }

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IOtpRepository _otpRepository;
        private readonly IPasswordService _passwordService;
        private readonly IOtpService _otpService;
        private readonly IEmailService _emailService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUserRepository userRepository,
            IOtpRepository otpRepository,
            IPasswordService passwordService,
            IOtpService otpService,
            IEmailService emailService,
            IJwtTokenGenerator jwtTokenGenerator,
            ILogger<AuthService> logger)
        {
            _userRepository = userRepository;
            _otpRepository = otpRepository;
            _passwordService = passwordService;
            _otpService = otpService;
            _emailService = emailService;
            _jwtTokenGenerator = jwtTokenGenerator;
            _logger = logger;
        }

        public async Task<(bool success, string message, User? user)> RegisterAsync(string username, string email, string password)
        {
            try
            {
                // Validate password strength
                if (!_passwordService.IsPasswordStrong(password))
                {
                    return (false, "La contraseña debe tener al menos 8 caracteres, incluir mayúsculas, minúsculas, números y símbolos.", null);
                }

                // Check if username already exists
                if (await _userRepository.UsernameExistsAsync(username))
                {
                    return (false, "El nombre de usuario ya está en uso.", null);
                }

                // Check if email already exists
                if (await _userRepository.EmailExistsAsync(email))
                {
                    return (false, "El correo electrónico ya está registrado.", null);
                }

                // Create new user
                var user = new User
                {
                    Username = username.Trim(),
                    Email = email.Trim().ToLower(),
                    PasswordHash = _passwordService.HashPassword(password),
                    IsVerified = true
                };

                var createdUser = await _userRepository.AddAsync(user);

                // Send welcome email (fire and forget)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendWelcomeEmailAsync(user.Email, user.Username);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to send welcome email to {Email}", user.Email);
                    }
                });

                _logger.LogInformation("User registered successfully: {Username}", username);
                return (true, "Usuario registrado exitosamente.", createdUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration for {Username}", username);
                return (false, "Error durante el registro. Por favor, intenta nuevamente.", null);
            }
        }

        public async Task<(bool success, string message, string? otpCode)> LoginAsync(string email, string password)
        {
            try
            {
                // Find user by EMAIL only
                var user = await _userRepository.GetByEmailAsync(email);

                if (user == null)
                {
                    _logger.LogWarning("Login attempt for non-existent email: {Email}", email);
                    return (false, "Email o contraseña incorrectos.", null);
                }

                // Verify password
                if (!_passwordService.VerifyPassword(password, user.PasswordHash))
                {
                    _logger.LogWarning("Invalid password attempt for email: {Email}", email);
                    return (false, "Email o contraseña incorrectos.", null);
                }

                // Check if there's already a valid, unused OTP for this user within the last 30 seconds
                // to prevent duplicate OTP generation on rapid re-submissions
                var existingOtp = await _otpRepository.GetLatestValidOtpAsync(user.Id);
                if (existingOtp != null && !existingOtp.IsUsed && existingOtp.ExpiresAt > DateTime.UtcNow.AddSeconds(570))
                {
                    _logger.LogInformation("Valid OTP already exists for user {UserId}, reusing it instead of generating new one", user.Id);
                    return (true, "Código de verificación enviado a tu correo electrónico.", existingOtp.Code);
                }

                // Invalidate any existing OTPs for this user
                await _otpRepository.InvalidateUserOtpsAsync(user.Id);

                // Generate OTP
                var otpCode = _otpService.GenerateOtp();
                var otp = new OtpCode
                {
                    UserId = user.Id,
                    Code = otpCode,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                    IsUsed = false,
                    IsActive = true // ✅ INICIALIZAR COMO ACTIVO
                };

                await _otpRepository.AddAsync(otp);
                _logger.LogInformation("OTP saved to database - UserId: {UserId}, OTP: {OtpCode}, Expires: {ExpiresAt}", user.Id, otpCode, otp.ExpiresAt);

                // Send OTP email
                var emailSent = await _emailService.SendOtpEmailAsync(user.Email, user.Username, otpCode);

                if (!emailSent)
                {
                    _logger.LogError("Failed to send OTP email to {Email}", user.Email);
                    return (false, "Error al enviar el código de verificación. Por favor, intenta nuevamente.", null);
                }

                _logger.LogInformation("OTP sent successfully to {Email} for user {Username}. OTP: {OtpCode}", 
                    user.Email, user.Username, otpCode);
                return (true, "Código de verificación enviado a tu correo electrónico.", otpCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for {Email}", email);
                return (false, "Error durante el proceso de login. Por favor, intenta nuevamente.", null);
            }
        }

        public async Task<(bool success, string message, User? user, string? token)> VerifyOtpAsync(string email, string otpCode)
        {
            try
            {
                // Find user by EMAIL
                var user = await _userRepository.GetByEmailAsync(email);

                if (user == null)
                {
                    _logger.LogWarning("User not found for email: {Email}", email);
                    return (false, "Usuario no encontrado.", null, null);
                }

                // Get latest valid OTP
                var latestOtp = await _otpRepository.GetLatestValidOtpAsync(user.Id);
                
                // ✅ LOGS DETALLADOS PARA DEBUG
                _logger.LogInformation("OTP Verification - User: {UserId}, Email: {Email}, Provided: '{ProvidedOtp}', Stored: '{StoredOtp}', Expiry: {Expiry}, Now: {Now}, IsUsed: {IsUsed}, IsActive: {IsActive}", 
                    user.Id, email, otpCode, latestOtp?.Code, latestOtp?.ExpiresAt, DateTime.UtcNow, latestOtp?.IsUsed, latestOtp?.IsActive);
                
                if (latestOtp == null)
                {
                    _logger.LogWarning("No valid OTP found for user {UserId}", user.Id);
                    return (false, "Código de verificación inválido o expirado.", null, null);
                }

                if (!_otpService.ValidateOtp(otpCode, latestOtp.Code, latestOtp.ExpiresAt))
                {
                    _logger.LogWarning("OTP validation failed for user {UserId}. Provided: '{ProvidedOtp}', Stored: '{StoredOtp}', NormalizedProvided: '{NormalizedProvided}', NormalizedStored: '{NormalizedStored}'", 
                        user.Id, otpCode, latestOtp.Code, 
                        _otpService.NormalizeOtp(otpCode), 
                        _otpService.NormalizeOtp(latestOtp.Code));
                    return (false, "Código de verificación inválido o expirado.", null, null);
                }

                // Mark OTP as used
                latestOtp.IsUsed = true;
                latestOtp.UpdatedAt = DateTime.UtcNow;
                await _otpRepository.UpdateAsync(latestOtp);

                // Update last login
                await _userRepository.UpdateLastLoginAsync(user.Id);

                // Generate JWT token
                var token = _jwtTokenGenerator.GenerateToken(user);

                _logger.LogInformation("User {Username} logged in successfully with OTP", user.Username);
                return (true, "Login exitoso.", user, token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during OTP verification for {Email}", email);
                return (false, "Error durante la verificación. Por favor, intenta nuevamente.", null, null);
            }
        }
    }
}