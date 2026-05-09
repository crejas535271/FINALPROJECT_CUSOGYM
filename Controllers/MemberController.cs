using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CUSO_FinalProject.Data;
using System.Linq;

namespace CUSO_FinalProject.Controllers
{
    public class MemberController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MemberController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            // Redirect any legacy dashboard route to Home/Index
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
