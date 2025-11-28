using PoGroove.Desktop.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public interface IEqualizerService
{
    Task<List<EqualizerPreset>> GetPresetsAsync();
    Task SavePresetAsync(EqualizerPreset preset);
    Task DeletePresetAsync(int presetId);
    Task ApplyPresetAsync(EqualizerPreset preset);
    Task ResetAsync();
    void SetEnabled(bool enabled);
}