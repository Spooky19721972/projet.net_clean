using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;
using Project_v.Utilities;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StudentsController : Controller
    {
        private readonly SmartStudyContext _context;

        public StudentsController(SmartStudyContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Etudiants
                .Include(e => e.IdNavigation)
                .Include(e => e.Groupe)
                .ToListAsync();
            return View(students);
        }

        public IActionResult Create()
        {
            ViewBag.Groupes = _context.Groupes.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string nom, string prenom, string email, string password, string matricule, long? groupeId)
        {
            if (ModelState.IsValid)
            {
                if (_context.Utilisateurs.Any(u => u.Email == email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    ViewBag.Groupes = _context.Groupes.ToList();
                    return View();
                }

                var hashedPassword = SecurityHelper.HashPassword(password);
                var user = new Utilisateur
                {
                    Nom = nom,
                    Prenom = prenom,
                    Email = email,
                    MotDePasseHash = hashedPassword,
                    Role = "Etudiant"
                };

                _context.Utilisateurs.Add(user);
                await _context.SaveChangesAsync();

                var etudiant = new Etudiant
                {
                    Id = user.Id,
                    Apogee = matricule,
                    GroupeId = groupeId,
                    Niveau = "L1" // Default value
                };
                _context.Etudiants.Add(etudiant);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            ViewBag.Groupes = _context.Groupes.ToList();
            return View();
        }

        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var etudiant = await _context.Etudiants
                .Include(e => e.IdNavigation)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (etudiant == null) return NotFound();

            ViewBag.Groupes = _context.Groupes.ToList();
            return View(etudiant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, string nom, string prenom, string email, string matricule, long? groupeId)
        {
            var etudiant = await _context.Etudiants
               .Include(e => e.IdNavigation)
               .FirstOrDefaultAsync(e => e.Id == id);

            if (etudiant == null) return NotFound();

            if (ModelState.IsValid)
            {
                etudiant.IdNavigation.Nom = nom;
                etudiant.IdNavigation.Prenom = prenom;
                etudiant.IdNavigation.Email = email;
                etudiant.Apogee = matricule;
                etudiant.GroupeId = groupeId;

                _context.Update(etudiant);
                _context.Update(etudiant.IdNavigation);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            ViewBag.Groupes = _context.Groupes.ToList();
            return View(etudiant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var etudiant = await _context.Etudiants.FindAsync(id);
            if (etudiant != null)
            {
                var user = await _context.Utilisateurs.FindAsync(id);
                _context.Etudiants.Remove(etudiant);
                if (user != null) _context.Utilisateurs.Remove(user);
                
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
