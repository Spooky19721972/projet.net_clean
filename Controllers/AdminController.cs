using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly SmartStudyContext _context;

        public AdminController(SmartStudyContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ManageSchedule()
        {
            var schedules = await _context.EmploiDuTemps.Include(e => e.Groupe).ToListAsync();
            return View(schedules);
        }

        [HttpGet]
        public IActionResult CreateSchedule()
        {
            ViewBag.Groupes = _context.Groupes.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSchedule(long groupeId)
        {
            var adminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value);
            
            var schedule = new EmploiDuTemp
            {
                GroupeId = groupeId,
                AdminId = adminId
            };

            _context.EmploiDuTemps.Add(schedule);
            await _context.SaveChangesAsync();
            return RedirectToAction("ManageSchedule");
        }
        /*
        [HttpPost]
        public async Task<IActionResult> GenerateBulletin(long etudiantId)
        {
            var bulletin = new Bulletin
            {
                EtudiantId = etudiantId,
                AdminId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value),
                DateGeneration = DateTime.Now,
                Statut = 1 
            };

            _context.Bulletins.Add(bulletin);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        */
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }
        /*
        [HttpPost]
        public async Task<IActionResult> CreateUser(string prenom, string nom, string email, string password, string role, string apogee, string specialite, string niveau)
        {
            if (_context.Utilisateurs.Any(u => u.Email == email))
            {
                ViewBag.Error = "Email already exists.";
                return View();
            }

            if (string.IsNullOrEmpty(role))
            {
                ViewBag.Error = "Please select a valid Role.";
                return View();
            }

            var hashedPassword = Project_v.Utilities.SecurityHelper.HashPassword(password);
            var user = new Utilisateur
            {
                Prenom = prenom,
                Nom = nom,
                Email = email,
                MotDePasseHash = hashedPassword,
                Role = role
            };

            _context.Utilisateurs.Add(user);
            await _context.SaveChangesAsync();

            if (role == "Etudiant")
            {
                var etudiant = new Etudiant
                {
                    Id = user.Id,
                    Apogee = apogee,
                    Niveau = niveau ?? "L1"
                };
                _context.Etudiants.Add(etudiant);
            }
            else if (role == "Professeur")
            {
                var prof = new Professeur
                {
                    Id = user.Id,
                    Specialite = !string.IsNullOrEmpty(specialite) ? specialite : "Général"
                };
                _context.Professeurs.Add(prof);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }*/
    }
}
