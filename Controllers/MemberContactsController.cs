using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;

namespace CUSO_FinalProject.Controllers
{
    public class MemberContactsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MemberContactsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return RedirectToAction("Login", "Account");
            var contacts = _context.Contacts.Where(c => c.MemberId == memberId).OrderByDescending(c => c.Id).ToList();
            return View(contacts);
        }

        [HttpGet]
        public IActionResult Create() { return View(new Contact()); }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Contact contact)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (memberId == null) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(contact);
            contact.MemberId = memberId;
            _context.Contacts.Add(contact);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            var contact = _context.Contacts.FirstOrDefault(c => c.Id == id && c.MemberId == memberId);
            if (contact == null) return RedirectToAction("Index");
            return View(contact);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Contact updated)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            if (!ModelState.IsValid) return View(updated);
            var contact = _context.Contacts.FirstOrDefault(c => c.Id == updated.Id && c.MemberId == memberId);
            if (contact == null) return RedirectToAction("Index");
            contact.Name = updated.Name;
            contact.Email = updated.Email;
            contact.Phone = updated.Phone;
            contact.Notes = updated.Notes;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var memberId = HttpContext.Session.GetInt32("MemberId");
            var contact = _context.Contacts.FirstOrDefault(c => c.Id == id && c.MemberId == memberId);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

