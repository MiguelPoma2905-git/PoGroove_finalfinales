namespace PoGroove.Desktop.Backend.Services.Security
{
    public interface IOtpService
    {
        string GenerateOtp();
        bool ValidateOtp(string providedOtp, string storedOtp, DateTime storedExpiry);
        string NormalizeOtp(string otp); // ✅ NUEVO MÉTODO PARA DEBUG
    }

    public class OtpService : IOtpService
    {
        private readonly Random _random = new();
        private readonly ILogger<OtpService> _logger;

        public OtpService(ILogger<OtpService> logger)
        {
            _logger = logger;
        }

        public string GenerateOtp()
        {
            var otp = _random.Next(100000, 999999).ToString();
            _logger.LogInformation("Generated OTP: {Otp}", otp);
            return otp;
        }

        public string NormalizeOtp(string otp)
        {
            if (string.IsNullOrWhiteSpace(otp))
                return string.Empty;

            // Normalizar: quitar espacios, guiones, puntos, etc. y solo mantener dígitos
            var normalized = System.Text.RegularExpressions.Regex.Replace(otp, @"[^\d]", "");
            _logger.LogDebug("OTP Normalization - Original: '{Original}', Normalized: '{Normalized}'", otp, normalized);
            return normalized;
        }

        public bool ValidateOtp(string providedOtp, string storedOtp, DateTime storedExpiry)
        {
            // ✅ LOGS DETALLADOS
            _logger.LogInformation("OTP Validation - Provided: '{ProvidedOtp}', Stored: '{StoredOtp}', Expiry: {Expiry}, Now: {Now}", 
                providedOtp, storedOtp, storedExpiry, DateTime.UtcNow);

            // Primero verificar expiración
            if (storedExpiry < DateTime.UtcNow)
            {
                _logger.LogWarning("OTP expired - StoredExpiry: {StoredExpiry}, UtcNow: {UtcNow}", storedExpiry, DateTime.UtcNow);
                return false;
            }

            if (string.IsNullOrWhiteSpace(providedOtp) || string.IsNullOrWhiteSpace(storedOtp))
            {
                _logger.LogWarning("OTP validation failed - Empty provided or stored OTP");
                return false;
            }

            // Normalizar ambos códigos
            var providedNormalized = NormalizeOtp(providedOtp);
            var storedNormalized = NormalizeOtp(storedOtp);

            _logger.LogInformation("OTP Normalized Comparison - Provided: '{ProvidedNormalized}', Stored: '{StoredNormalized}'", 
                providedNormalized, storedNormalized);

            if (string.IsNullOrEmpty(providedNormalized) || string.IsNullOrEmpty(storedNormalized))
            {
                _logger.LogWarning("OTP validation failed - Empty normalized OTP");
                return false;
            }

            // Comparación exacta
            var isValid = providedNormalized == storedNormalized;
            
            if (!isValid)
            {
                _logger.LogWarning("OTP comparison failed - Provided: '{ProvidedNormalized}' != Stored: '{StoredNormalized}'", 
                    providedNormalized, storedNormalized);
            }
            else
            {
                _logger.LogInformation("OTP validation successful");
            }

            return isValid;
        }
    }
}