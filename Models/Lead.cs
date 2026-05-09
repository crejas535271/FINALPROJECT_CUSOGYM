using System;
using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class Lead
    {
        public int Id { get; set; }
        [Required, StringLength(120)] public string Name { get; set; }
        [EmailAddress] public string Email { get; set; }
        [Phone] public string Phone { get; set; }
        [StringLength(80)] public string Stage { get; set; } = "Prospect"; // Prospect, Qualified, Proposal, Negotiation, Won, Lost
        [StringLength(200)] public string Program { get; set; }
        public decimal? Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        [StringLength(500)] public string Notes { get; set; }
    }
}


