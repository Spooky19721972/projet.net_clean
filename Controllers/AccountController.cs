using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;
using Project_v.Utilities;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Project_v.Controllers
{
    public class AccountController : Controller
    {
        private readonly SmartStudyContext _context;

        public AccountController(SmartStudyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Email and Password are required.";
                return View();
            }

            var hashedPassword = SecurityHelper.HashPassword(password);

            var user = await _context.Utilisateurs
                .Include(u => u.Admin)
                .Include(u => u.Etudiant)
                .Include(u => u.Professeur)
                .FirstOrDefaultAsync(u => u.Email == email && u.MotDePasseHash == hashedPassword);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(type: ClaimTypes.NameIdentifier, value: user.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{user.Prenom} {user.Nom}"),
                new Claim(ClaimTypes.Email, user.Email)
            };

            if (user.Admin != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }
            else if (user.Etudiant != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Etudiant"));
            }
            else if (user.Professeur != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Professeur"));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Set Session Variables
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", $"{user.Prenom} {user.Nom}");
            HttpContext.Session.SetString("UserEmail", user.Email);
            
            if (user.Admin != null)
            {
                HttpContext.Session.SetString("UserRole", "Admin");
            }
            else if (user.Etudiant != null)
            {
                HttpContext.Session.SetString("UserRole", "Etudiant");
            }
            else if (user.Professeur != null)
            {
                HttpContext.Session.SetString("UserRole", "Professeur");
            }

            if (user.Admin != null)
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (user.Etudiant != null)
            {
                return RedirectToAction("Index", "Etudiant");
            }
            else if (user.Professeur != null)
            {
                return RedirectToAction("Index", "Professeur");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }
    }
}
