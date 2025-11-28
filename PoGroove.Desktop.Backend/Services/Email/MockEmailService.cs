namespace PoGroove.Desktop.Backend.Services.Email
{
    public class MockEmailService : IEmailService
    {
        private readonly ILogger<MockEmailService> _logger;

        public MockEmailService(ILogger<MockEmailService> logger)
        {
            _logger = logger;
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string username, string otpCode)
        {
            _logger.LogInformation("📧 [MOCK] OTP Email would be sent to: {Email} for user: {Username} with OTP: {OtpCode}", toEmail, username, otpCode);
            _logger.LogInformation("🔐 OTP Code for {Username}: {OtpCode}", username, otpCode);
            
            // Simular envío de email
            await Task.Delay(100);
            return true;
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string username)
        {
            _logger.LogInformation("📧 [MOCK] Welcome Email would be sent to: {Email} for user: {Username}", toEmail, username);
            
            // Simular envío de email
            await Task.Delay(100);
            return true;
        }
    }
}