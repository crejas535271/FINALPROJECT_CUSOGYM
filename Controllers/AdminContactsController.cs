using Microsoft.AspNetCore.Mvc;
using CUSO_FinalProject.Data;
using System.Linq;

namespace CUSO_FinalProject.Controllers
{
    public class AdminContactsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminContactsController(ApplicationDbContext context) { _context = context; }

        public IActionResult Index(string q)
        {
            var list = _context.Contacts.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                list = list.Where(c => (c.Name ?? "").Contains(q) || (c.Email ?? "").Contains(q) || (c.Phone ?? "").Contains(q));
            return View(list.OrderByDescending(c => c.Id).ToList());
        }
    }
}

