using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CUSO_FinalProject.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public string Role { get; set; } = "User";

        // Email verification
        public bool IsEmailVerified { get; set; } = false;
        [NotMapped]
        public string PendingEmailCode { get; set; }

        [NotMapped]
        public string FullName => ($"{FirstName} {LastName}").Trim();
    }
}
