using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public interface IOtpRepository : IRepository<OtpCode>
    {
        Task<OtpCode?> GetLatestValidOtpAsync(int userId);
        Task<bool> InvalidateUserOtpsAsync(int userId);
    }
}