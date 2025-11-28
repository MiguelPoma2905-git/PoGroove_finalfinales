using System.Collections.Generic;

namespace PoGroove.Desktop.Models;

public class EqualizerPreset
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<float> BandValues { get; set; } = new();
}