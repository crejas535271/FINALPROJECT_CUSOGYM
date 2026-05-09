using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;

namespace CUSO_FinalProject.Controllers
{
    public class AdminMarketingController : Controller
    {
        public AdminMarketingController(ApplicationDbContext context) { }

        public IActionResult Index()
        {
            ViewData["Title"] = "Marketing Automation";
            var campaigns = new[]
            {
                new Campaign{ Id=1, Name="September Promo", Channel="Email", AudienceSegment="Active Members", ScheduleAt=DateTime.UtcNow.AddDays(2), Status="Scheduled", OpenRate=42, ClickRate=8.2, Conversions=12 },
                new Campaign{ Id=2, Name="Trial Nurture", Channel="SMS", AudienceSegment="Trials", ScheduleAt=DateTime.UtcNow.AddDays(-3), Status="Sent", OpenRate=68, ClickRate=12.5, Conversions=25 },
                new Campaign{ Id=3, Name="New Year Fitness", Channel="Social", AudienceSegment="Prospects", ScheduleAt=DateTime.UtcNow.AddDays(30), Status="Draft" }
            }.OrderByDescending(c => c.UpdatedAt ?? c.CreatedAt).ToList();
            return View(campaigns);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Title"] = "New Campaign";
            return View(new Campaign());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Campaign model)
        {
            if (!ModelState.IsValid) return View(model);
            model.CreatedAt = DateTime.UtcNow;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewData["Title"] = "Edit Campaign";
            return View(new Campaign { Id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Campaign model)
        {
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Segments() { ViewData["Title"] = "Segments"; return View(); }
        public IActionResult Offers() { ViewData["Title"] = "Offers & Discounts"; return View(); }
        public IActionResult Workflows() { ViewData["Title"] = "Lead Nurture Workflows"; return View(); }
    }
}

