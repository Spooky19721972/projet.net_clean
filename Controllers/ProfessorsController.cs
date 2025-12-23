using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;
using Project_v.Utilities;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProfessorsController : Controller
    {
        private readonly SmartStudyContext _context;

        public ProfessorsController(SmartStudyContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var professors = await _context.Professeurs
                .Include(p => p.IdNavigation)
                .ToListAsync();
            return View(professors);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string nom, string prenom, string email, string password, string specialite)
        {
            if (ModelState.IsValid)
            {
                if (_context.Utilisateurs.Any(u => u.Email == email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View();
                }

                var hashedPassword = SecurityHelper.HashPassword(password);
                var user = new Utilisateur
                {
                    Nom = nom,
                    Prenom = prenom,
                    Email = email,
                    MotDePasseHash = hashedPassword,
                    Role = "Professeur"
                };

                _context.Utilisateurs.Add(user);
                await _context.SaveChangesAsync();

                var professeur = new Professeur
                {
                    Id = user.Id,
                    Specialite = !string.IsNullOrEmpty(specialite) ? specialite : "Général"
                };
                _context.Professeurs.Add(professeur);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var professeur = await _context.Professeurs
                .Include(p => p.IdNavigation)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (professeur == null) return NotFound();

            return View(professeur);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, string nom, string prenom, string email, string specialite)
        {
             var professeur = await _context.Professeurs
                .Include(p => p.IdNavigation)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (professeur == null) return NotFound();

            if (ModelState.IsValid)
            {
                professeur.IdNavigation.Nom = nom;
                professeur.IdNavigation.Prenom = prenom;
                professeur.IdNavigation.Email = email;
                professeur.Specialite = specialite;

                _context.Update(professeur);
                _context.Update(professeur.IdNavigation);
                await _context.SaveChangesAsync();
                
                return RedirectToAction(nameof(Index));
            }
            return View(professeur);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var professeur = await _context.Professeurs.FindAsync(id);
            if (professeur != null)
            {
                 var user = await _context.Utilisateurs.FindAsync(id);
                _context.Professeurs.Remove(professeur);
                if (user != null) _context.Utilisateurs.Remove(user);
                
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
