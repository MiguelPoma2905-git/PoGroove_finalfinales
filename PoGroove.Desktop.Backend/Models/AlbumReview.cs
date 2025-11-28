using System.ComponentModel.DataAnnotations;

namespace PoGroove.Desktop.Backend.Models
{
    public class AlbumReview : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(255)]
        public string AlbumName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string Artist { get; set; } = string.Empty;
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Genre { get; set; } = string.Empty;
        
        [Required]
        public string ReviewText { get; set; } = string.Empty;
        
        public byte[]? AlbumCover { get; set; }
        
        public bool IsPublished { get; set; } = false;
        
        public DateTime? PublishedAt { get; set; }
        
        // Navigation property
        public virtual User User { get; set; } = null!;
    }
}