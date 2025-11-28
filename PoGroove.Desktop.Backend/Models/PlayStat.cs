using System.ComponentModel.DataAnnotations;

namespace PoGroove.Desktop.Backend.Models
{
    public class PlayStat : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int MusicFileId { get; set; }
        
        [Required]
        public DateTime PlayedAt { get; set; }
        
        public TimeSpan PlayDuration { get; set; }
        
        public bool Completed { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual MusicFile MusicFile { get; set; } = null!;
    }
}