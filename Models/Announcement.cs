using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class Announcement
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [Required]
        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        public DateTime? ExpiresAt { get; set; }
    }
}
