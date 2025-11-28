using System.ComponentModel.DataAnnotations;

namespace PoGroove.Desktop.Backend.Models
{
    public class MusicFile : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string FileFormat { get; set; } = string.Empty;
        
        public long FileSize { get; set; }
        
        public TimeSpan Duration { get; set; }
        
        // Metadata
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string Artist { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string Album { get; set; } = string.Empty;
        
        public int? TrackNumber { get; set; }
        
        public int? Year { get; set; }
        
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;
        
        public byte[]? AlbumArt { get; set; }
        
        public int? Bitrate { get; set; }
        
        public int? SampleRate { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual ICollection<PlayStat> PlayStats { get; set; } = new List<PlayStat>();
    }
}