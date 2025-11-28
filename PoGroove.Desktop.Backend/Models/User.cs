using System.ComponentModel.DataAnnotations;

namespace PoGroove.Desktop.Backend.Models
{
    public class User : BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsVerified { get; set; } = false;
        
        public DateTime? LastLogin { get; set; }
        
        // Navigation properties
        public virtual ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
        public virtual ICollection<MusicFile> MusicFiles { get; set; } = new List<MusicFile>();
        public virtual ICollection<AlbumReview> AlbumReviews { get; set; } = new List<AlbumReview>();
        public virtual ICollection<PlayStat> PlayStats { get; set; } = new List<PlayStat>();
        public virtual ICollection<EqualizerPreset> EqualizerPresets { get; set; } = new List<EqualizerPreset>();
    }
}