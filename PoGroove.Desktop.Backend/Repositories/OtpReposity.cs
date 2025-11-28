using Microsoft.EntityFrameworkCore;
using PoGroove.Desktop.Backend.Data;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public class OtpRepository : BaseRepository<OtpCode>, IOtpRepository
    {
        private readonly ILogger<OtpRepository> _logger;

        public OtpRepository(ApplicationDbContext context, ILogger<OtpRepository> logger) : base(context)
        {
            _logger = logger;
        }

        public async Task<OtpCode?> GetLatestValidOtpAsync(int userId)
        {
            try 
            {
                var otp = await _dbSet
                    .Where(otp => otp.UserId == userId && 
                                 !otp.IsUsed && 
                                 otp.ExpiresAt > DateTime.UtcNow && 
                                 otp.IsActive)
                    .OrderByDescending(otp => otp.CreatedAt)
                    .FirstOrDefaultAsync();
                
                _logger.LogInformation("GetLatestValidOtpAsync - UserId: {UserId}, Found: {Found}, OTP: {OtpCode}", 
                    userId, otp != null, otp?.Code);
                
                return otp;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetLatestValidOtpAsync for user {UserId}", userId);
                return null;
            }
        }

        public async Task<bool> InvalidateUserOtpsAsync(int userId)
        {
            var activeOtps = await _dbSet
                .Where(otp => otp.UserId == userId && !otp.IsUsed && otp.IsActive)
                .ToListAsync();

            foreach (var otp in activeOtps)
            {
                otp.IsUsed = true;
                otp.UpdatedAt = DateTime.UtcNow;
            }

            if (activeOtps.Any())
            {
                await _context.SaveChangesAsync();
            }

            return true;
        }
    }
}