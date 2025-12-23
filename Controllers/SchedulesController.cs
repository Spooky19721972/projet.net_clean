using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_v.Models;
using System.Security.Claims;

namespace Project_v.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SchedulesController : Controller
    {
        private readonly SmartStudyContext _context;

        public SchedulesController(SmartStudyContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var schedules = await _context.EmploiDuTemps
                .Include(e => e.Groupe)
                .ToListAsync();
            return View(schedules);
        }

        public IActionResult Create()
        {
            ViewBag.Groupes = _context.Groupes.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(long groupeId, int semestre)
        {
            var adminId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            
            var schedule = new EmploiDuTemp
            {
                GroupeId = groupeId,
                Semestre = semestre,
                AdminId = adminId
            };

            _context.EmploiDuTemps.Add(schedule);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = schedule.Id });
        }

        public async Task<IActionResult> Details(long id)
        {
            var schedule = await _context.EmploiDuTemps
                .Include(e => e.Groupe)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (schedule == null) return NotFound();

            ViewBag.Professeurs = await _context.Professeurs
                .Include(p => p.IdNavigation) // To get names
                .ToListAsync();

            return View(schedule);
        }

        // API for Calendar
        [HttpGet]
        public async Task<IActionResult> GetEvents(long id)
        {
            var seances = await _context.Seances
                .Where(s => s.EmploiDuTempsId == id)
                .Include(s => s.Professeur)
                .ThenInclude(p => p.IdNavigation)
                .ToListAsync();

            var events = seances.Select(s => new
            {
                id = s.Id,
                title = $"{s.Salle} - {(s.Professeur?.IdNavigation?.Nom ?? "Unknown")}",
                startTime = s.HeureDebut, // Format expected "10:30"
                endTime = s.HeureFin,
                daysOfWeek = new[] { GetDayIndex(s.JourSemaine) }, // 1 = Monday
                // We use recurring events for the timetable
                color = "#3788d8",
                allDay = false
            });

            return Json(events);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] SeanceEventViewModel model)
        {
            if (model == null) return BadRequest();

            var seance = new Seance
            {
                EmploiDuTempsId = model.ScheduleId,
                JourSemaine = GetDayName(model.DayOfWeek),
                HeureDebut = model.StartTime,
                HeureFin = model.EndTime,
                Salle = model.Room,
                ProfesseurId = model.ProfessorId
            };

            _context.Seances.Add(seance);
            await _context.SaveChangesAsync();

            return Ok(new { id = seance.Id });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEvent(long id)
        {
            var seance = await _context.Seances.FindAsync(id);
            if (seance != null)
            {
                _context.Seances.Remove(seance);
                await _context.SaveChangesAsync();
            }
            return Ok();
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

        private string GetDayName(int index)
        {
            return index switch
            {
                0 => "Dimanche",
                1 => "Lundi",
                2 => "Mardi",
                3 => "Mercredi",
                4 => "Jeudi",
                5 => "Vendredi",
                6 => "Samedi",
                _ => "Lundi"
            };
        }
    }

    public class SeanceEventViewModel
    {
        public long ScheduleId { get; set; }
        public int DayOfWeek { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Room { get; set; }
        public long ProfessorId { get; set; }
    }
}
