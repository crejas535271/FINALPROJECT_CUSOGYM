using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CUSO_FinalProject.Models
{
    [Table("Billing")] // Map to existing dbo.Billing table
    public class Billing
    {
        [Key]
        [Column("BillingId")] // Map PK name
        public long Id { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        [MaxLength(50)]
        public string PlanCode { get; set; } = "Standard"; // Basic | Standard | Premium

        [Required]
        [MaxLength(100)]
        public string PlanName { get; set; } = "Complete";

        // 0 = Monthly, 1 = Quarterly, 2 = Yearly (mapped to SQL tinyint)
        [Range(0, 2)]
        public byte BillingInterval { get; set; } = 0;

        [Range(0, 999999)]
        public decimal Amount { get; set; }

        [Range(0, 999999)]
        public decimal ConvenienceFee { get; set; } = 0m;

        [Required]
        [MaxLength(30)]
        public string PaymentMethod { get; set; } = "GCash";

        // Pending | Paid | Failed
        [Required]
        [MaxLength(20)]
        public string PaymentStatus { get; set; } = "Pending";

        [MaxLength(100)]
        public string? ProviderReferenceId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? GCashAccountName { get; set; }

        [MaxLength(400)]
        public string? ReceiptFilePath { get; set; }

        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public DateTime? NextBillDate { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAtUtc { get; set; }
    }
}


