using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CUSO_FinalProject.Data;
using System.Linq;
using CUSO_FinalProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CUSO_FinalProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdminLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("AdminName"));
        }

        public IActionResult Index()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");

            var now = DateTime.UtcNow;
            var firstOfMonth = new DateTime(now.Year, now.Month, 1);

            var totalUsers = _context.Members.Count();
            var trainersCount = _context.Trainers.Count();
            var pendingPayments = _context.Billings.Count(b => b.PaymentStatus == "Pending");
            var failedPayments = 0; // removed from dashboard KPIs
            // Get latest billing record per member using a join on the group's max CreatedAtUtc
            var latestPerMember = _context.Billings
                .GroupBy(b => b.MemberId)
                .Select(g => new { MemberId = g.Key, LatestCreatedAtUtc = g.Max(x => x.CreatedAtUtc) });

            var activeMembers = (from b in _context.Billings
                                 join lm in latestPerMember
                                   on new { b.MemberId, b.CreatedAtUtc } equals new { lm.MemberId, CreatedAtUtc = lm.LatestCreatedAtUtc }
                                 where b.PaymentStatus == "Paid" && b.PeriodEnd > now
                                 select b.MemberId).Count();
            var revenueThisMonth = _context.Billings
                .Where(b => b.PaymentStatus == "Paid" && b.PaidAtUtc >= firstOfMonth)
                .Sum(b => (decimal?)b.Amount) ?? 0m;
            var revenueAllTime = _context.Billings
                .Where(b => b.PaymentStatus == "Paid")
                .Sum(b => (decimal?)b.Amount) ?? 0m;

            var recentMembers = _context.Members
                .Where(m => m.Role != "Admin")
                .OrderByDescending(m => m.CreatedAt)
                .Take(5)
                .ToList();

            var recentPayments = _context.Billings
                .OrderByDescending(b => b.CreatedAtUtc)
                .Take(6)
                .Select(b => new PaymentRowViewModel { Payment = b, MemberName = _context.Members.Where(m => m.Id == b.MemberId).Select(m => m.FullName).FirstOrDefault() ?? "-" })
                .ToList();

            // Monthly revenue for dashboard chart (last 6 months)
            var months = new List<string>();
            var values = new List<decimal>();
            for (int i = 5; i >= 0; i--)
            {
                var monthStart = new DateTime(now.Year, now.Month, 1).AddMonths(-i);
                var monthEnd = monthStart.AddMonths(1);
                var sum = _context.Billings.Where(b => b.PaymentStatus == "Paid" && b.PaidAtUtc >= monthStart && b.PaidAtUtc < monthEnd)
                    .Sum(b => (decimal?)b.Amount) ?? 0m;
                months.Add(monthStart.ToString("MMM yy"));
                values.Add(sum);
            }
            ViewBag.DashMonthLabels = months;
            ViewBag.DashMonthRevenue = values;

            // Get recent announcements
            var recentAnnouncements = _context.Announcements
                .Where(a => a.IsActive)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .Select(a => new
                {
                    Title = a.Title,
                    Message = a.Message,
                    CreatedBy = a.CreatedBy,
                    CreatedAt = a.CreatedAt
                })
                .ToList();
            ViewBag.RecentAnnouncements = recentAnnouncements;

            var model = new DashboardViewModel
            {
                TotalUsers = totalUsers,
                ActiveMembers = activeMembers,
                PendingPayments = pendingPayments,
                FailedPayments = failedPayments,
                RevenueThisMonth = revenueThisMonth,
                RevenueAllTime = revenueAllTime,
                TrainersCount = trainersCount,
                RecentMembers = recentMembers,
                RecentPayments = recentPayments
            };

            ViewBag.AdminName = HttpContext.Session.GetString("AdminName");
            return View(model);
        }

        public IActionResult ManageUsers(int page = 1)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");

            const int pageSize = 7;
            if (page < 1) page = 1;

            var totalCount = _context.Members.Count(m => m.Role != "Admin");
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var users = _context.Members
                .Where(m => m.Role != "Admin")
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageSize = pageSize;
            // Latest membership/payment status per member
            var statusByMember = _context.Billings
                .GroupBy(b => b.MemberId)
                .Select(g => new { MemberId = g.Key, Status = g.OrderByDescending(x => x.CreatedAtUtc).Select(x => x.PaymentStatus).FirstOrDefault() })
                .ToDictionary(x => x.MemberId, x => x.Status ?? "-");
            ViewBag.MemberPaymentStatus = statusByMember;
            return View(users);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddUser(Member user)
        {
            if (ModelState.IsValid)
            {
                _context.Members.Add(user);
                _context.SaveChanges();
                TempData["Success"] = "User added successfully!";
                return RedirectToAction("ManageUsers");
            }
            TempData["Error"] = "Failed to add user.";
            return RedirectToAction("ManageUsers");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(Member user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Members.Find(user.Id);
                if (existingUser != null)
                {
                    existingUser.FirstName = user.FirstName;
                    existingUser.LastName = user.LastName;
                    existingUser.Email = user.Email;
                    existingUser.Role = user.Role;
                    _context.SaveChanges();
                    TempData["Success"] = "User updated successfully!";
                }
                return RedirectToAction("ManageUsers");
            }
            TempData["Error"] = "Failed to update user.";
            return RedirectToAction("ManageUsers");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ArchiveUser(int id)
        {
            var user = _context.Members.Find(id);
            if (user != null)
            {
                // For now, perform a soft delete by switching role to "Inactive" or remove the record
                // Here we just remove the record to avoid schema changes
                _context.Members.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = "User removed successfully!";
            }
            return RedirectToAction("ManageUsers");
        }
        // Removed Permissions and Branches pages per request

        public IActionResult MemberRegistration()
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");
            return View();
        }

        public IActionResult TrainerModule(int page = 1)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");

            const int pageSize = 7;
            if (page < 1) page = 1;

            var totalCount = _context.Trainers.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var trainers = _context.Trainers
                .OrderBy(t => t.FullName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageSize = pageSize;

            return View(trainers);
        }

        // FitnessPrograms page removed per request

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTrainer(Trainer trainer)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid)
            {
                var errors = string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = string.IsNullOrWhiteSpace(errors) ? "Invalid trainer data." : errors;
                return RedirectToAction("TrainerModule");
            }
            _context.Trainers.Add(trainer);
            _context.SaveChanges();
            TempData["Success"] = "Trainer added.";
            return RedirectToAction("TrainerModule");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditTrainer(Trainer trainer)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");
            var existing = _context.Trainers.Find(trainer.Id);
            if (existing == null) { TempData["Error"] = "Trainer not found."; return RedirectToAction("TrainerModule"); }
            existing.FullName = trainer.FullName;
            existing.Email = trainer.Email;
            existing.Specialization = trainer.Specialization;
            existing.Status = trainer.Status;
            _context.SaveChanges();
            TempData["Success"] = "Trainer updated.";
            return RedirectToAction("TrainerModule");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ArchiveTrainer(int id)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");
            var t = _context.Trainers.Find(id);
            if (t != null)
            {
                _context.Trainers.Remove(t);
                _context.SaveChanges();
                TempData["Success"] = "Trainer archived.";
            }
            return RedirectToAction("TrainerModule");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAnnouncement(string Title, string Message, DateTime? ExpiresAt)
        {
            if (!IsAdminLoggedIn()) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(Title) || string.IsNullOrWhiteSpace(Message))
            {
                TempData["Error"] = "Title and Message are required.";
                return RedirectToAction("Index");
            }

            var adminName = HttpContext.Session.GetString("AdminName") ?? "Unknown Admin";

            var announcement = new Announcement
            {
                Title = Title.Trim(),
                Message = Message.Trim(),
                CreatedBy = adminName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                ExpiresAt = ExpiresAt
            };

            _context.Announcements.Add(announcement);
            _context.SaveChanges();

            TempData["Success"] = "Announcement sent successfully to all members!";
            return RedirectToAction("Index");
        }
    }
}
