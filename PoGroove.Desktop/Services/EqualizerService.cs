using PoGroove.Desktop.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace PoGroove.Desktop.Services;

public class EqualizerService : IEqualizerService
{
    private readonly string _presetsPath;
    private List<EqualizerPreset> _presets = new();
    private bool _isEnabled = true;

    public EqualizerService()
    {
        _presetsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PoGroove",
            "equalizer_presets.json"
        );

        LoadPresetsFromDisk();
        CreateDefaultPresets();
    }

    public Task<List<EqualizerPreset>> GetPresetsAsync()
    {
        return Task.FromResult(_presets);
    }

    public async Task SavePresetAsync(EqualizerPreset preset)
    {
        preset.Id = _presets.Any() ? _presets.Max(p => p.Id) + 1 : 1;
        _presets.Add(preset);
        await SavePresetsToDisk();
    }

    public async Task DeletePresetAsync(int presetId)
    {
        _presets.RemoveAll(p => p.Id == presetId);
        await SavePresetsToDisk();
    }

    public Task ApplyPresetAsync(EqualizerPreset preset)
    {
        return Task.CompletedTask;
    }

    public Task ResetAsync()
    {
        return Task.CompletedTask;
    }

    public void SetEnabled(bool enabled)
    {
        _isEnabled = enabled;
    }

    private void LoadPresetsFromDisk()
    {
        try
        {
            if (File.Exists(_presetsPath))
            {
                var json = File.ReadAllText(_presetsPath);
                _presets = JsonSerializer.Deserialize<List<EqualizerPreset>>(json) ?? new();
            }
        }
        catch
        {
            _presets = new();
        }
    }

    private async Task SavePresetsToDisk()
    {
        try
        {
            var directory = Path.GetDirectoryName(_presetsPath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(_presets, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });

            await File.WriteAllTextAsync(_presetsPath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving presets: {ex.Message}");
        }
    }

    private void CreateDefaultPresets()
    {
        if (_presets.Any())
            return;

        _presets.Add(new EqualizerPreset
        {
            Id = 1,
            Name = "Flat",
            BandValues = new List<float> { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }
        });

        _presets.Add(new EqualizerPreset
        {
            Id = 2,
            Name = "Rock",
            BandValues = new List<float> { 4, 3, -2, -3, -1, 2, 4, 5, 5, 5 }
        });

        _presets.Add(new EqualizerPreset
        {
            Id = 3,
            Name = "Pop",
            BandValues = new List<float> { -1, 3, 5, 4, 0, -1, -1, -1, 3, 5 }
        });

        _presets.Add(new EqualizerPreset
        {
            Id = 4,
            Name = "Jazz",
            BandValues = new List<float> { 3, 2, 1, 2, -2, -2, 0, 1, 2, 3 }
        });

        _presets.Add(new EqualizerPreset
        {
            Id = 5,
            Name = "Classical",
            BandValues = new List<float> { 4, 3, 2, 0, -1, -1, 0, 2, 3, 4 }
        });
    }
}