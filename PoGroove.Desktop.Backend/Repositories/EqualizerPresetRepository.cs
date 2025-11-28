using Microsoft.EntityFrameworkCore;
using PoGroove.Desktop.Backend.Data;
using PoGroove.Desktop.Backend.Models;

namespace PoGroove.Desktop.Backend.Repositories
{
    public class EqualizerPresetRepository : BaseRepository<EqualizerPreset>, IEqualizerPresetRepository
    {
        public EqualizerPresetRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<EqualizerPreset>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(ep => ep.UserId == userId && ep.IsActive)
                .OrderBy(ep => ep.Name)
                .ToListAsync();
        }

        public async Task<EqualizerPreset?> GetDefaultPresetAsync(int userId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(ep => ep.UserId == userId && 
                                         ep.IsDefault && 
                                         ep.IsActive);
        }

        public async Task<bool> SetAsDefaultAsync(int presetId, int userId)
        {
            // Reset all presets to non-default for this user
            var userPresets = await _dbSet
                .Where(ep => ep.UserId == userId && ep.IsActive)
                .ToListAsync();

            foreach (var preset in userPresets)
            {
                preset.IsDefault = false;
                preset.UpdatedAt = DateTime.UtcNow;
            }

            // Set the specified preset as default
            var targetPreset = userPresets.FirstOrDefault(ep => ep.Id == presetId);
            if (targetPreset != null)
            {
                targetPreset.IsDefault = true;
                targetPreset.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}