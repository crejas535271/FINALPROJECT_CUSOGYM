namespace CUSO_FinalProject.Models
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveMembers { get; set; }
        public int PendingPayments { get; set; }
        public int FailedPayments { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal RevenueAllTime { get; set; }
        public int TrainersCount { get; set; }

        public List<Member> RecentMembers { get; set; } = new();
        public List<PaymentRowViewModel> RecentPayments { get; set; } = new();
    }
}
