using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;
using BCrypt.Net;

namespace CUSO_FinalProject.Controllers
{
    public class AdminSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminSettingsController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index()
        {
            // Prefer unified Members table for admin accounts (Role = "Admin")
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null) return RedirectToAction("Login", "Account");

            var adminMember = _context.Members.FirstOrDefault(m => m.Id == adminId);
            if (adminMember != null)
            {
                return View(model: adminMember);
            }

            // Fallback to legacy Admins table if present
            var admin = _context.Admins.FirstOrDefault(a => a.Id == adminId);
            return View(model: admin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(int id, string fullName, string email)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null || id != adminId) return RedirectToAction("Login", "Account");
            // Try update in Members first
            var member = _context.Members.FirstOrDefault(x => x.Id == id);
            if (member != null)
            {
                var parts = (fullName ?? string.Empty).Trim().Split(' ');
                member.FirstName = parts.FirstOrDefault() ?? string.Empty;
                member.LastName = string.Join(' ', parts.Skip(1)).Trim();
                member.Email = (email ?? string.Empty).Trim();
                _context.SaveChanges();
                TempData["Success"] = "Profile updated.";
                return RedirectToAction("Index");
            }

            // Fallback legacy Admin update
            var a = _context.Admins.FirstOrDefault(x => x.Id == id);
            if (a == null) return RedirectToAction("Index");
            a.FullName = (fullName ?? string.Empty).Trim();
            a.Email = (email ?? string.Empty).Trim();
            _context.SaveChanges();
            TempData["Success"] = "Profile updated.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(int id, string currentPassword, string newPassword, string confirmPassword)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null || id != adminId) return RedirectToAction("Login", "Account");
            if ((newPassword ?? string.Empty) != (confirmPassword ?? string.Empty))
            {
                TempData["Error"] = "New password and confirm password do not match.";
                return RedirectToAction("Index");
            }

            // Try change in Members first
            var member = _context.Members.FirstOrDefault(x => x.Id == id);
            if (member != null)
            {
                if (!BCrypt.Net.BCrypt.Verify(currentPassword ?? string.Empty, member.PasswordHash))
                {
                    TempData["Error"] = "Current password is incorrect.";
                    return RedirectToAction("Index");
                }
                member.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword ?? string.Empty);
                _context.SaveChanges();
                TempData["Success"] = "Password changed.";
                return RedirectToAction("Index");
            }

            // Fallback legacy Admin change
            var a = _context.Admins.FirstOrDefault(x => x.Id == id);
            if (a == null) return RedirectToAction("Index");
            if (!BCrypt.Net.BCrypt.Verify(currentPassword ?? string.Empty, a.PasswordHash))
            {
                TempData["Error"] = "Current password is incorrect.";
                return RedirectToAction("Index");
            }
            a.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword ?? string.Empty);
            _context.SaveChanges();
            TempData["Success"] = "Password changed.";
            return RedirectToAction("Index");
        }
    }
}

