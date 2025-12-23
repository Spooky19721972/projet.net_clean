using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;
using System.Security.Claims;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Professeur")]
    public class ProfesseurController : Controller
    {
        private readonly SmartStudyContext _context;

        public ProfesseurController(SmartStudyContext context)
        {
            _context = context;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var professor = await _context.Professeurs
                .Include(p => p.IdNavigation)
                .FirstOrDefaultAsync(p => p.Id == userId);

            // Fetch basic stats
            ViewBag.CourseCount = await _context.Seances.CountAsync(s => s.ProfesseurId == userId);
            ViewBag.ExerciseCount = await _context.Exercices.CountAsync(e => e.ProfesseurId == userId);

            return View(professor);
        }

        // My Schedule (Calendar)
        public IActionResult Schedule()
        {
            return View();
        }

        // API for Schedule Events
        [HttpGet]
        public async Task<IActionResult> GetMyEvents()
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var seances = await _context.Seances
                .Include(s => s.EmploiDuTemps)
                .ThenInclude(e => e.Groupe)
                .Where(s => s.ProfesseurId == userId)
                .ToListAsync();

            var events = seances.Select(s => new
            {
                id = s.Id,
                title = $"{s.EmploiDuTemps.Groupe.Nom} ({s.Salle})",
                startTime = s.HeureDebut,
                endTime = s.HeureFin,
                daysOfWeek = new[] { GetDayIndex(s.JourSemaine) },
                color = "#1abc9c" // Teal color for professor view
            });

            return Json(events);
        }

        // Exercises Management
        public async Task<IActionResult> Exercises()
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var exercises = await _context.Exercices
                .Include(e => e.Groupe)
                .Where(e => e.ProfesseurId == userId)
                .OrderByDescending(e => e.DatePublication)
                .ToListAsync();
            return View(exercises);
        }

        public IActionResult CreateExercise()
        {
            ViewBag.Groupes = _context.Groupes.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExercise(QCM model, string AssignmentType)
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            
            // Validate specific logic
            if (AssignmentType == "QUIZ")
            {
                // It's a QCM
                model.ProfesseurId = userId;
                model.DatePublication = DateTime.Now;
                
                // Clear validation for navigation props
                ModelState.Remove("Groupe");
                ModelState.Remove("Professeur");
                foreach (var key in ModelState.Keys.Where(k => k.Contains(".Exercice") || k.Contains(".Question") || k.Contains("IdNavigation")).ToList())
                {
                     ModelState.Remove(key);
                }
                
                // Set default question type
                if (model.Questions != null)
                {
                    foreach (var q in model.Questions)
                    {
                        q.Type = "MultipleChoice";
                    }
                }

                if (ModelState.IsValid)
                {
                    _context.Exercices.Add(model); // Adds as QCM
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Exercises));
                }
            }
            else
            {
                // It's a file upload (Standard Exercice)
                var exercice = new Exercice
                {
                    Titre = model.Titre,
                    Description = model.Description,
                    DateLimite = model.DateLimite,
                    GroupeId = model.GroupeId,
                    DatePublication = DateTime.Now,
                    ProfesseurId = userId
                };

                ModelState.Remove("Groupe");
                ModelState.Remove("Professeur");
                // Remove Questions validation errors since we don't care about them for File upload
                foreach (var key in ModelState.Keys.Where(k => k.StartsWith("Questions")).ToList())
                {
                    ModelState.Remove(key);
                }

                if (ModelState.IsValid)
                {
                    _context.Exercices.Add(exercice); // Adds as Exercice (Discriminator = Exercice)
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Exercises));
                }
            }
            
            ViewBag.Groupes = _context.Groupes.ToList();
            return View(model);
        }

        public async Task<IActionResult> Submissions(long id) // exerciseId
        {
             var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
             var exercise = await _context.Exercices
                 .Include(e => e.Groupe)
                 .Include(e => e.Soumissions)
                 .ThenInclude(s => s.Etudiant)
                 .ThenInclude(st => st.IdNavigation)
                 .FirstOrDefaultAsync(e => e.Id == id && e.ProfesseurId == userId);

             if (exercise == null) return NotFound();
             
             // Fetch all students in the group
             var allStudents = await _context.Etudiants
                 .Include(s => s.IdNavigation)
                 .Where(s => s.GroupeId == exercise.GroupeId)
                 .OrderBy(s => s.IdNavigation.Nom)
                 .ToListAsync();
             
             ViewBag.GroupStudents = allStudents;

             return View(exercise);
        }

        // Helpers
        private int GetDayIndex(string day)
        {
            return day.ToLower() switch
            {
                "dimanche" => 0,
                "lundi" => 1,
                "mardi" => 2,
                "mercredi" => 3,
                "jeudi" => 4,
                "vendredi" => 5,
                "samedi" => 6,
                _ => 1
            };
        }
    }
}
