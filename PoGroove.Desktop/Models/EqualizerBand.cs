using CommunityToolkit.Mvvm.ComponentModel;

namespace PoGroove.Desktop.Models;

public partial class EqualizerBand : ObservableObject
{
    [ObservableProperty]
    private int _frequency;

    [ObservableProperty]
    private float _gain;
}