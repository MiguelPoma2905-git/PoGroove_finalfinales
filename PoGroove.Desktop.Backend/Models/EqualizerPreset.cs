using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace PoGroove.Desktop.Backend.Models
{
    public class EqualizerPreset : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        // Store EQ bands as JSON
        public string BandsJson { get; set; } = string.Empty;
        
        public bool IsDefault { get; set; } = false;
        
        // Navigation property
        public virtual User User { get; set; } = null!;
        
        // Helper property to work with bands
        [NotMapped]
        public List<EqualizerBand> Bands
        {
            get => JsonSerializer.Deserialize<List<EqualizerBand>>(BandsJson) ?? new List<EqualizerBand>();
            set => BandsJson = JsonSerializer.Serialize(value);
        }
    }

    public class EqualizerBand
    {
        public int Frequency { get; set; }
        public float Gain { get; set; }
        public float Bandwidth { get; set; }
    }
}