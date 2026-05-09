using System;
using System.ComponentModel.DataAnnotations;

namespace CUSO_FinalProject.Models
{
    public class Campaign
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; }

        [Required, StringLength(40)]
        public string Channel { get; set; } // Email, SMS, Social

        [StringLength(120)]
        public string AudienceSegment { get; set; }

        public DateTime? ScheduleAt { get; set; }

        [StringLength(40)]
        public string Status { get; set; } = "Draft"; // Draft, Scheduled, Sent

        [Range(0, 100)]
        public double? OpenRate { get; set; }

        [Range(0, 100)]
        public double? ClickRate { get; set; }

        public int? Conversions { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}


