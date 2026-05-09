using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;
using BCrypt.Net;

namespace CUSO_FinalProject.Controllers
{
    public class MemberSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MemberSettingsController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index()
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return RedirectToAction("Login", "Account");
            var m = _context.Members.FirstOrDefault(x => x.Id == memberId);
            return View(m);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(int id, string firstName, string lastName, string email)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null || id != memberId) return RedirectToAction("Login", "Account");
            var m = _context.Members.FirstOrDefault(x => x.Id == id);
            if (m == null) return RedirectToAction("Index");
            var ti = System.Globalization.CultureInfo.CurrentCulture.TextInfo;
            m.FirstName = ti.ToTitleCase((firstName ?? string.Empty).Trim().ToLower());
            m.LastName = ti.ToTitleCase((lastName ?? string.Empty).Trim().ToLower());
            m.Email = (email ?? string.Empty).Trim();
            _context.SaveChanges();
            TempData["Success"] = "Profile updated.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(int id, string currentPassword, string newPassword, string confirmPassword)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null || id != memberId) return RedirectToAction("Login", "Account");
            var m = _context.Members.FirstOrDefault(x => x.Id == id);
            if (m == null) return RedirectToAction("Index");
            if ((newPassword ?? string.Empty) != (confirmPassword ?? string.Empty))
            {
                TempData["Error"] = "New password and confirm password do not match.";
                return RedirectToAction("Index");
            }
            if (!BCrypt.Net.BCrypt.Verify(currentPassword ?? string.Empty, m.PasswordHash))
            {
                TempData["Error"] = "Current password is incorrect.";
                return RedirectToAction("Index");
            }
            m.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword ?? string.Empty);
            _context.SaveChanges();
            TempData["Success"] = "Password changed.";
            return RedirectToAction("Index");
        }
    }
}

