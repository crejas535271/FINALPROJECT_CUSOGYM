using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CUSO_FinalProject.Data;
using System.Collections.Generic;

namespace CUSO_FinalProject.Controllers
{
    public class AdminReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminReportsController(ApplicationDbContext context) { _db = context; }

        public IActionResult Index(string range = "30")
        {
            ViewData["Title"] = "Reports";
            ViewBag.Range = range;

            // KPIs
            var totalMembers = _db.Members.Count();
            var paidPayments = _db.Billings.Where(b => b.PaymentStatus == "Paid");
            var revenue = paidPayments.Sum(b => (decimal?)(b.Amount + b.ConvenienceFee)) ?? 0m;
            var pending = _db.Billings.Count(b => b.PaymentStatus == "Pending");
            ViewBag.TotalMembers = totalMembers;
            ViewBag.TotalRevenue = revenue;
            ViewBag.PendingPayments = pending;

            // Payment status breakdown (ensure all keys exist)
            var rawStatus = _db.Billings
                .GroupBy(b => b.PaymentStatus)
                .ToDictionary(g => g.Key, g => g.Count());
            var statusCounts = new Dictionary<string, int> { { "Paid", 0 }, { "Pending", 0 }, { "Failed", 0 } };
            foreach (var kv in rawStatus) statusCounts[kv.Key] = kv.Value;
            ViewBag.StatusCounts = statusCounts;

            // Revenue last 6 months
            var months = new List<string>();
            var values = new List<decimal>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);
                var sum = _db.Billings.Where(b => b.PaymentStatus == "Paid" && b.PaidAtUtc >= monthStart && b.PaidAtUtc < monthEnd)
                    .Sum(b => (decimal?)(b.Amount + b.ConvenienceFee)) ?? 0m;
                months.Add(monthStart.ToString("MMM yy"));
                values.Add(sum);
            }
            ViewBag.MonthLabels = months;
            ViewBag.MonthRevenue = values;

            // New members per month (last 6)
            var memberCounts = new List<int>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);
                memberCounts.Add(_db.Members.Count(m => m.CreatedAt >= monthStart && m.CreatedAt < monthEnd));
            }
            ViewBag.MemberCounts = memberCounts;

            // Paid memberships per month (last 6)
            var paidMembershipCounts = new List<int>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);
                paidMembershipCounts.Add(_db.Billings.Count(b => b.PaymentStatus == "Paid" && b.PaidAtUtc >= monthStart && b.PaidAtUtc < monthEnd));
            }
            ViewBag.PaidMembershipCounts = paidMembershipCounts;

            // Top plans (Paid only) - using PlanCode
            var planGroups = _db.Billings
                .Where(b => b.PaymentStatus == "Paid")
                .GroupBy(b => b.PlanCode)
                .Select(g => new { Plan = g.Key, C = g.Count() })
                .OrderByDescending(x => x.C)
                .Take(5)
                .ToList();
            ViewBag.PlanLabels = planGroups.Select(x => x.Plan ?? "-").ToList();
            ViewBag.PlanCounts = planGroups.Select(x => x.C).ToList();

            // New members list (last 6 months)
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var newMembers = _db.Members
                .Where(m => m.CreatedAt >= sixMonthsAgo && (m.Role ?? "User") != "Admin")
                .OrderByDescending(m => m.CreatedAt)
                .Take(4)
                .Select(m => new
                {
                    Name = m.FullName,
                    Email = m.Email,
                    CreatedAt = m.CreatedAt,
                    Role = m.Role
                })
                .ToList();
            ViewBag.NewMembers = newMembers;

            return View();
        }

        [HttpPost]
        public IActionResult ExportToExcel()
        {
            // Get all the data for export
            var totalMembers = _db.Members.Count();
            var paidPayments = _db.Billings.Where(b => b.PaymentStatus == "Paid");
            var revenue = paidPayments.Sum(b => (decimal?)(b.Amount + b.ConvenienceFee)) ?? 0m;
            var pending = _db.Billings.Count(b => b.PaymentStatus == "Pending");

            // Revenue last 6 months
            var months = new List<string>();
            var values = new List<decimal>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);
                var sum = _db.Billings.Where(b => b.PaymentStatus == "Paid" && b.PaidAtUtc >= monthStart && b.PaidAtUtc < monthEnd)
                    .Sum(b => (decimal?)(b.Amount + b.ConvenienceFee)) ?? 0m;
                months.Add(monthStart.ToString("MMM yyyy"));
                values.Add(sum);
            }

            // Payment status breakdown
            var statusCounts = new Dictionary<string, int>();
            var rawStatus = _db.Billings
                .GroupBy(b => b.PaymentStatus)
                .ToDictionary(g => g.Key, g => g.Count());
            statusCounts["Paid"] = rawStatus.ContainsKey("Paid") ? rawStatus["Paid"] : 0;
            statusCounts["Pending"] = rawStatus.ContainsKey("Pending") ? rawStatus["Pending"] : 0;
            statusCounts["Failed"] = rawStatus.ContainsKey("Failed") ? rawStatus["Failed"] : 0;

            // Top plans
            var planGroups = _db.Billings
                .Where(b => b.PaymentStatus == "Paid")
                .GroupBy(b => b.PlanCode)
                .Select(g => new { Plan = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            // New members
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var newMembers = _db.Members
                .Where(m => m.CreatedAt >= sixMonthsAgo && (m.Role ?? "User") != "Admin")
                .OrderByDescending(m => m.CreatedAt)
                .Take(4)
                .Select(m => new
                {
                    Name = m.FullName,
                    Email = m.Email,
                    CreatedAt = m.CreatedAt,
                    Role = m.Role
                })
                .ToList();

            // Create CSV content
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("CUSO GYM - BUSINESS REPORTS");
            csv.AppendLine($"Generated on: {DateTime.UtcNow.ToLocalTime():yyyy-MM-dd HH:mm:ss}");
            csv.AppendLine();

            csv.AppendLine("KEY PERFORMANCE INDICATORS");
            csv.AppendLine($"Total Members,{totalMembers}");
            csv.AppendLine($"Total Revenue (Paid),₱{revenue:N2}");
            csv.AppendLine($"Pending Payments,{pending}");
            csv.AppendLine();

            csv.AppendLine("REVENUE BY MONTH (Last 6 Months)");
            csv.AppendLine("Month,Revenue");
            for (int i = 0; i < months.Count; i++)
            {
                csv.AppendLine($"{months[i]},₱{values[i]:N2}");
            }
            csv.AppendLine();

            csv.AppendLine("PAYMENT STATUS BREAKDOWN");
            csv.AppendLine("Status,Count");
            foreach (var status in statusCounts)
            {
                csv.AppendLine($"{status.Key},{status.Value}");
            }
            csv.AppendLine();

            csv.AppendLine("TOP PLANS");
            csv.AppendLine("Plan Code,Subscriptions");
            foreach (var plan in planGroups)
            {
                csv.AppendLine($"{plan.Plan},{plan.Count}");
            }
            csv.AppendLine();

            csv.AppendLine("NEW MEMBERS (Last 6 Months)");
            csv.AppendLine("Name,Email,Role,Joined Date");
            foreach (var member in newMembers)
            {
                csv.AppendLine($"{member.Name},{member.Email},{member.Role},{member.CreatedAt.ToLocalTime():yyyy-MM-dd}");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"CUSO_GYM_Reports_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");
        }
    }
}

