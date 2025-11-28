using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public interface IEqualizerPresetRepository : IRepository<EqualizerPreset>
    {
        Task<IEnumerable<EqualizerPreset>> GetByUserIdAsync(int userId);
        Task<EqualizerPreset?> GetDefaultPresetAsync(int userId);
        Task<bool> SetAsDefaultAsync(int presetId, int userId);
    }
}