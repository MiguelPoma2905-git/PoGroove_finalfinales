using System.ComponentModel.DataAnnotations;

namespace PoGroove.Desktop.Backend.Models
{
    public class OtpCode : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(6)]
        public string Code { get; set; } = string.Empty;
        
        [Required]
        public DateTime ExpiresAt { get; set; }
        
        public bool IsUsed { get; set; } = false;
        
        // ✅ ELIMINA esta línea: public bool IsActive { get; set; } = true;
        // BaseEntity ya tiene IsActive, no hace falta duplicar
        
        // Navigation property
        public virtual User User { get; set; } = null!;
    }
}