using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Role { get; set; }

        [Required]
        public string Status { get; set; }
    }
}
