using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PoGroove.Desktop.Models;
using PoGroove.Desktop.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PoGroove.Desktop.ViewModels;

public partial class EqualizerViewModel : ViewModelBase
{
    private readonly IEqualizerService _equalizerService;

    [ObservableProperty]
    private ObservableCollection<EqualizerBand> _bands = new();

    [ObservableProperty]
    private ObservableCollection<EqualizerPreset> _presets = new();

    [ObservableProperty]
    private EqualizerPreset? _selectedPreset;

    [ObservableProperty]
    private bool _isEnabled = true;

    [ObservableProperty]
    private string _newPresetName = string.Empty;

    public EqualizerViewModel(IEqualizerService equalizerService)
    {
        _equalizerService = equalizerService;
        InitializeBands();
        _ = LoadPresetsAsync();
    }

    private void InitializeBands()
    {
        var frequencies = new[] { 32, 64, 125, 250, 500, 1000, 2000, 4000, 8000, 16000 };
        
        foreach (var freq in frequencies)
        {
            Bands.Add(new EqualizerBand
            {
                Frequency = freq,
                Gain = 0
            });
        }
    }

    [RelayCommand]
    private async Task LoadPresetsAsync()
    {
        var presets = await _equalizerService.GetPresetsAsync();
        Presets = new ObservableCollection<EqualizerPreset>(presets);
    }

    [RelayCommand]
    private async Task ApplyPreset(EqualizerPreset preset)
    {
        SelectedPreset = preset;
        
        for (int i = 0; i < Bands.Count && i < preset.BandValues.Count; i++)
        {
            Bands[i].Gain = preset.BandValues[i];
        }

        await _equalizerService.ApplyPresetAsync(preset);
    }

    [RelayCommand]
    private async Task SavePresetAsync()
    {
        if (string.IsNullOrWhiteSpace(NewPresetName))
            return;

        var preset = new EqualizerPreset
        {
            Name = NewPresetName,
            BandValues = Bands.Select(b => b.Gain).ToList()
        };

        await _equalizerService.SavePresetAsync(preset);
        await LoadPresetsAsync();
        
        NewPresetName = string.Empty;
    }

    [RelayCommand]
    private async Task DeletePreset(EqualizerPreset preset)
    {
        await _equalizerService.DeletePresetAsync(preset.Id);
        await LoadPresetsAsync();
    }

    [RelayCommand]
    private async Task ResetBands()
    {
        foreach (var band in Bands)
        {
            band.Gain = 0;
        }

        await _equalizerService.ResetAsync();
    }

    partial void OnIsEnabledChanged(bool value)
    {
        _equalizerService.SetEnabled(value);
    }
}