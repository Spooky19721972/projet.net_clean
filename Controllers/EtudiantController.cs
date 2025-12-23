using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;
using System.Security.Claims;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Etudiant")]
    public class EtudiantController : Controller
    {
        private readonly SmartStudyContext _context;
        private readonly IWebHostEnvironment _environment;

        public EtudiantController(SmartStudyContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var etudiant = await _context.Etudiants
                .Include(e => e.IdNavigation)
                .Include(e => e.Groupe)
                .FirstOrDefaultAsync(e => e.Id == userId);
            
            if (etudiant == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Fetch stats
            ViewBag.PendingExercises = await _context.Exercices
                .Where(e => e.GroupeId == etudiant.GroupeId && e.DateLimite > DateTime.Now)
                .CountAsync();

            return View(etudiant);
        }

        // My Schedule
        public IActionResult Schedule()
        {
            return View();
        }

        // API for Student Schedule
        [HttpGet]
        public async Task<IActionResult> GetMyGroupEvents()
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var etudiant = await _context.Etudiants.FindAsync(userId);

            if (etudiant == null || etudiant.GroupeId == null) return BadRequest();

            var seances = await _context.Seances
                .Include(s => s.Professeur)
                .ThenInclude(p => p.IdNavigation) // To get Professor Name
                .Include(s => s.EmploiDuTemps)
                .Where(s => s.EmploiDuTemps.GroupeId == etudiant.GroupeId)
                .ToListAsync();

            var events = seances.Select(s => new
            {
                id = s.Id,
                title = $"{s.Professeur.IdNavigation.Nom} ({s.Salle})",
                startTime = s.HeureDebut,
                endTime = s.HeureFin,
                daysOfWeek = new[] { GetDayIndex(s.JourSemaine) },
                color = "#2ecc71" // Green color for students
            });

            return Json(events);
        }

        // Exercises List
        public async Task<IActionResult> Exercises()
        {
            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var etudiant = await _context.Etudiants.FindAsync(userId);

            var exercises = await _context.Exercices
                .Include(e => e.Professeur)
                .ThenInclude(p => p.IdNavigation)
                .Include(e => e.Soumissions.Where(s => s.EtudiantId == userId))
                .Where(e => e.GroupeId == etudiant.GroupeId)
                .OrderBy(e => e.DateLimite)
                .ToListAsync();

            return View(exercises);
        }

        // Submit Page
        public async Task<IActionResult> Submit(long id)
        {
            var exercise = await _context.Exercices
                .Include(e => e.Groupe)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (exercise == null) return NotFound();

            if (exercise is QCM)
            {
                await _context.Entry((QCM)exercise)
                    .Collection(q => q.Questions)
                    .Query()
                    .Include(q => q.Choix)
                    .LoadAsync();
            }

            return View(exercise);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(long exerciceId, IFormFile? file)
        {
             var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
             var exercise = await _context.Exercices
                 .Include(e => e.Groupe)
                 .FirstOrDefaultAsync(e => e.Id == exerciceId); // Questions loaded conditionally below

             if (exercise == null) return NotFound();

             var soumission = new Soumission
             {
                 EtudiantId = userId,
                 ExerciceId = exerciceId,
                 DatePublication = DateTime.Now,
                 DateLimite = exercise.DateLimite, // Prevent SQL overflow
                 Statut = "Soumis" // Submitted
             };

             // Manual parsing of Reponses to satisfy Quiz logic (bypassing DictionaryBinder issues)
             Dictionary<long, List<long>>? reponses = null;
             if (Request.HasFormContentType)
             {
                 reponses = new Dictionary<long, List<long>>();
                 foreach (var key in Request.Form.Keys)
                 {
                     if (key.StartsWith("reponses["))
                     {
                         // Extract question ID from "reponses[123]"
                         var start = key.IndexOf('[') + 1;
                         var end = key.IndexOf(']');
                         if (start > 0 && end > start && long.TryParse(key.Substring(start, end - start), out long qId))
                         {
                             var values = Request.Form[key].Select(v => long.Parse(v)).ToList();
                             reponses[qId] = values;
                         }
                     }
                 }
             }

             // Correct logic: Check if it IS a QCM type, do not rely on Questions.Any() which might be empty before loading
             if (exercise is QCM qcm)
             {
                 // Load questions to grade
                 await _context.Entry(qcm)
                        .Collection(q => q.Questions)
                        .Query()
                        .Include(q => q.Choix)
                        .LoadAsync();

                 double score = 0;
                 if (reponses != null)
                 {
                     foreach (var question in qcm.Questions)
                     {
                         if (reponses.ContainsKey(question.Id))
                         {
                             var selectedChoiceIds = reponses[question.Id];
                             // Check if selected choices are correct
                             // Simple grading: All correct choices must be selected, no wrong ones.
                             var correctChoices = question.Choix.Where(c => c.EstCorrect).Select(c => c.Id).ToList();
                             
                             // Check if lists match (regardless of order)
                             bool isCorrect = !selectedChoiceIds.Except(correctChoices).Any() && !correctChoices.Except(selectedChoiceIds).Any();
                             
                             if (isCorrect)
                             {
                                 score += question.Points;
                             }
                         }
                     }
                 }
                 soumission.Note = (float)score;
                 soumission.FichierPath = "QUIZ_AUTO_GRADED"; // Marker
             }
             // CASE 2: FILE UPLOAD
             else 
             {
                 if (file == null || file.Length == 0)
                 {
                     ModelState.AddModelError("File", "Please upload a file.");
                     return View(exercise);
                 }

                 var uploadsFolder = Path.Combine(_environment.WebRootPath, "submissions");
                 if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                 var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                 var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                 using (var stream = new FileStream(filePath, FileMode.Create))
                 {
                     await file.CopyToAsync(stream);
                 }
                 soumission.FichierPath = "/submissions/" + uniqueFileName;
             }

             _context.Soumissions.Add(soumission);
             await _context.SaveChangesAsync();

             return RedirectToAction(nameof(Exercises));
        }

        // Helper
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
