using System.Diagnostics;
using CUSO_FinalProject.Models;
using CUSO_FinalProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace CUSO_FinalProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext db, IWebHostEnvironment env)
        {
            _logger = logger;
            _db = db;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Membership()
        {
            ViewData["Title"] = "Membership";
            return View();
        }

        // SelectMembership removed; Membership page handles plan selection

        public IActionResult Billing()
        {
            ViewData["Title"] = "Billing";
            return View();
        }

        public IActionResult PaymentConfirmation()
        {
            ViewData["Title"] = "Payment Confirmation";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitBilling(string plan, decimal amount, string gcashName, IFormFile? receiptFile)
        {
            // Get member id from session (fallback to 0)
            var memberId = HttpContext.Session.GetInt32("MemberId") ?? 0;

            // Derive plan labels
            var planCode = string.IsNullOrWhiteSpace(plan) ? "Standard" : plan;
            var planName = planCode == "Basic" ? "Essential" : planCode == "Premium" ? "Elite" : "Complete";

            var periodStart = DateTime.UtcNow.Date;
            var periodEnd = periodStart.AddMonths(1);

            string? savedPath = null;
            if (receiptFile != null && receiptFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "receipts");
                Directory.CreateDirectory(uploadsDir);
                var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(receiptFile.FileName)}";
                var fullPath = Path.Combine(uploadsDir, fileName);
                using (var stream = System.IO.File.Create(fullPath))
                {
                    await receiptFile.CopyToAsync(stream);
                }
                savedPath = $"/uploads/receipts/{fileName}";
            }

            var billing = new Billing
            {
                MemberId = memberId,
                PlanCode = planCode,
                PlanName = planName,
                BillingInterval = 0,
                Amount = amount,
                PaymentMethod = "GCash",
                PaymentStatus = "Pending",
                ReferenceNumber = $"CUSO-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..6]}",
                GCashAccountName = gcashName,
                ReceiptFilePath = savedPath,
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                NextBillDate = periodEnd
            };

            _db.Billings.Add(billing);
            await _db.SaveChangesAsync();

            return RedirectToAction("PaymentConfirmation", new { plan = planCode });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
