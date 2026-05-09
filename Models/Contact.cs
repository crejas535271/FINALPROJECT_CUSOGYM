using System;
using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class Contact
    {
        public int Id { get; set; }

        public int? MemberId { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}


