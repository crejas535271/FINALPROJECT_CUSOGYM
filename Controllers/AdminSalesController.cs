using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;

namespace CUSO_FinalProject.Controllers
{
    public class AdminSalesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminSalesController(ApplicationDbContext context) { _db = context; }

        public IActionResult Index(int page = 1)
        {
            ViewData["Title"] = "Sales Management";
            const int pageSize = 7;
            if (page < 1) page = 1;

            var totalCount = _db.Billings.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var payments = _db.Billings
                .OrderByDescending(b => b.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var memberLookup = _db.Members.ToDictionary(m => m.Id, m => m.FullName);
            var vm = payments.Select(p => new PaymentRowViewModel
            {
                Payment = p,
                MemberName = memberLookup.TryGetValue(p.MemberId, out var name) ? name : "-"
            }).ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageSize = pageSize;

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "New Lead";
            return View(new Lead());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Lead model)
        {
            if (!ModelState.IsValid) return View(model);
            model.CreatedAt = DateTime.UtcNow;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewData["Title"] = "Edit Lead";
            // Mock: return empty lead for editing UI
            return View(new Lead { Id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Lead model)
        {
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdatePaymentStatus(long id, string actionType)
        {
            var billing = _db.Billings.FirstOrDefault(b => b.Id == id);
            if (billing == null) return RedirectToAction(nameof(Index));

            if (string.Equals(actionType, "approve", StringComparison.OrdinalIgnoreCase))
            {
                billing.PaymentStatus = "Paid";
                billing.PaidAtUtc = DateTime.UtcNow;
            }
            else if (string.Equals(actionType, "reject", StringComparison.OrdinalIgnoreCase))
            {
                billing.PaymentStatus = "Failed";
            }
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetPaymentStatus(long id, string status)
        {
            var billing = _db.Billings.FirstOrDefault(b => b.Id == id);
            if (billing == null) return RedirectToAction(nameof(Index));

            var normalized = (status ?? string.Empty).Trim();
            if (normalized != "Pending" && normalized != "Paid" && normalized != "Failed")
            {
                return RedirectToAction(nameof(Index));
            }

            billing.PaymentStatus = normalized;
            billing.PaidAtUtc = normalized == "Paid" ? DateTime.UtcNow : null;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
