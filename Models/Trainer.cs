using System;
using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class Trainer
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(160)]
        public string Email { get; set; }

        [MaxLength(160)]
        public string? Specialization { get; set; }

        // Active | Inactive
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}


