using CUSO_FinalProject.Data;
using CUSO_FinalProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using BCrypt.Net;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System;

namespace CUSO_FinalProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔹 LOGIN (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 🔹 LOGIN (POST) — detects Admin vs Member and redirects accordingly
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter email and password.";
                return View();
            }

            // Single-table auth: Members table contains Role ("Admin" | "User")
            var member = await _context.Members.FirstOrDefaultAsync(m => m.Email == email);
            if (member != null && BCrypt.Net.BCrypt.Verify(password, member.PasswordHash))
            {
                // Block login if email is not verified – resend code and redirect to verify page
                if (!(member.IsEmailVerified))
                {
                    var newCode = new System.Random().Next(100000, 999999).ToString();
                    HttpContext.Session.SetString($"verify:{member.Id}", newCode);

                    var htmlBody = $@"<div style='font-family:Segoe UI,Roboto,Helvetica,Arial,sans-serif;max-width:640px;margin:auto;padding:16px;'>
                        <h2 style='margin:0 0 12px'>CUSO GYM</h2>
                        <p style='margin:0 0 6px;'>Hi {System.Net.WebUtility.HtmlEncode(member.FirstName)},</p>
                        <p style='margin:0 0 6px;'>Here is your verification code to finish setting up your account:</p>
                        <div style='font-size:28px;font-weight:700;letter-spacing:3px;background:#111;color:#fff;display:inline-block;padding:10px 18px;border-radius:10px;'>{newCode}</div>
                        <p style='margin:16px 0 6px;color:#555'>This code expires in 10 minutes.</p>
                    </div>";
                    await SendEmailAsync(member.Email, "CUSO GYM – Verify your email", htmlBody, isHtml: true);
                    TempData["Info"] = "Please verify your email. We sent a new 6-digit code.";
                    return RedirectToAction("VerifyEmail", new { id = member.Id });
                }

                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("MemberId", member.Id);
                HttpContext.Session.SetString("MemberName", member.FullName);
                HttpContext.Session.SetString("UserRole", member.Role ?? "User");

                if ((member.Role ?? "User").Equals("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    // Also set Admin-specific session keys for AdminController compatibility
                    HttpContext.Session.SetInt32("AdminId", member.Id);
                    HttpContext.Session.SetString("AdminName", member.FullName);
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        // 🔹 LOGOUT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // 🔹 REGISTER (GET)
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // 🔹 REGISTER (POST) — creates Member account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var exists = await _context.Members.AnyAsync(m => m.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "Email is already registered.");
                return View(model);
            }

            var member = new Member
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = "User"
            };
            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            // Generate 6-digit code
            var code = new System.Random().Next(100000, 999999).ToString();
            HttpContext.Session.SetString($"verify:{member.Id}", code);

            // Build rich email content
            var htmlBody = $@"<div style='font-family:Segoe UI,Roboto,Helvetica,Arial,sans-serif;max-width:640px;margin:auto;padding:16px;'>
                <h2 style='margin:0 0 12px'>CUSO GYM</h2>
                <p style='margin:0 0 6px;'>Hi {System.Net.WebUtility.HtmlEncode(member.FirstName)},</p>
                <p style='margin:0 0 6px;'>Thanks for creating an account with <strong>CUSO GYM</strong>. To keep your account secure we need to confirm that this email belongs to you.</p>
                <p style='margin:12px 0;font-size:14px;color:#555'>Enter the verification code below on the website to finish setting up your account:</p>
                <div style='font-size:28px;font-weight:700;letter-spacing:3px;background:#111;color:#fff;display:inline-block;padding:10px 18px;border-radius:10px;'>{code}</div>
                <p style='margin:16px 0 6px;color:#555'>For your security, this code will expire in 10 minutes. If you didn't start this verification, you can safely ignore this email.</p>
                <hr style='border:none;border-top:1px solid #eee;margin:18px 0' />
                <p style='margin:0 0 6px;color:#666;font-size:13px'>Need help? Reply to this email or contact us via the message icon on the website.</p>
                <p style='margin:0;color:#666;font-size:13px'>CUSO GYM • Fitness Club</p>
            </div>";

            // Send email via Gmail SMTP
            await SendEmailAsync(member.Email, "CUSO GYM – Verify your email", htmlBody, isHtml: true);

            // Redirect to verify page
            return RedirectToAction("VerifyEmail", new { id = member.Id });
        }

        // 🔹 VERIFY EMAIL
        [HttpGet]
        public IActionResult VerifyEmail(int id)
        {
            ViewBag.MemberId = id;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyEmail(int id, string code)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return RedirectToAction("Register");

            var expected = HttpContext.Session.GetString($"verify:{id}");
            if (!string.IsNullOrEmpty(expected) && expected == (code ?? string.Empty).Trim())
            {
                member.IsEmailVerified = true;
                await _context.SaveChangesAsync();

                // Login after verification
                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("MemberId", member.Id);
                HttpContext.Session.SetString("MemberName", member.FullName);
                HttpContext.Session.SetString("UserRole", member.Role);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.MemberId = id;
            ViewBag.Error = "Invalid code. Please try again.";
            return View();
        }

        // 🔹 RESEND VERIFICATION CODE
        [HttpGet]
        public async Task<IActionResult> ResendVerification(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null) return RedirectToAction("Register");

            var code = new System.Random().Next(100000, 999999).ToString();
            HttpContext.Session.SetString($"verify:{member.Id}", code);

            var htmlBody = $@"<div style='font-family:Segoe UI,Roboto,Helvetica,Arial,sans-serif;max-width:640px;margin:auto;padding:16px;'>
                <h2 style='margin:0 0 12px'>CUSO GYM</h2>
                <p style='margin:0 0 6px;'>Hi {System.Net.WebUtility.HtmlEncode(member.FirstName)},</p>
                <p style='margin:0 0 6px;'>Here is your verification code:</p>
                <div style='font-size:28px;font-weight:700;letter-spacing:3px;background:#111;color:#fff;display:inline-block;padding:10px 18px;border-radius:10px;'>{code}</div>
                <p style='margin:16px 0 6px;color:#555'>This code expires in 10 minutes.</p>
            </div>";
            await SendEmailAsync(member.Email, "CUSO GYM – Verify your email", htmlBody, isHtml: true);

            TempData["Info"] = "A new code has been sent.";
            return RedirectToAction("VerifyEmail", new { id = member.Id });
        }

        private async Task SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            try
            {
                var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential("cusogym@gmail.com", "axdnosfezrnnpkaa")
                };
                var mail = new MailMessage()
                {
                    From = new MailAddress("cusogym@gmail.com", "CUSO GYM"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };
                mail.To.Add(to);
                await client.SendMailAsync(mail);
            }
            catch { /* swallow for demo; handle/log in production */ }
        }
    }
}
