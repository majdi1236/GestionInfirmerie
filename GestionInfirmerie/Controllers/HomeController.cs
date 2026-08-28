using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInfirmerie.Data;
using GestionInfirmerie.ViewModels;

namespace GestionInfirmerie.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // La page d'accueil reste accessible à tous (Admin + Infirmier)
            // mais son contenu affiché dépendra du rôle (voir la vue)
            return View();
        }

        // Seul l'Admin peut récupérer les statistiques globales
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            var viewModel = new DashboardViewModel
            {
                NbEmployes = await _context.Employes.CountAsync(),
                NbAccidents = await _context.Accidents.CountAsync(),
                NbIncidents = await _context.Incidents.CountAsync(),
                NbVisites = await _context.VisitesMedicales.CountAsync()
            };

            return Json(viewModel);
        }

        // Seul l'Admin peut récupérer les statistiques par jour (pour les courbes)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetStatsParJour()
        {
            var dateDebut = DateTime.Today.AddDays(-29);

            var accidentsParJour = await _context.Accidents
                .Where(a => a.DateAccident >= dateDebut)
                .GroupBy(a => a.DateAccident.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var incidentsParJour = await _context.Incidents
                .Where(i => i.DateIncident >= dateDebut)
                .GroupBy(i => i.DateIncident.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var visitesParJour = await _context.VisitesMedicales
                .Where(v => v.DateVisite >= dateDebut)
                .GroupBy(v => v.DateVisite.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var viewModel = new StatsParJourViewModel();

            for (var date = dateDebut; date <= DateTime.Today; date = date.AddDays(1))
            {
                viewModel.Labels.Add(date.ToString("dd/MM"));
                viewModel.Accidents.Add(accidentsParJour.FirstOrDefault(a => a.Date == date)?.Count ?? 0);
                viewModel.Incidents.Add(incidentsParJour.FirstOrDefault(i => i.Date == date)?.Count ?? 0);
                viewModel.Visites.Add(visitesParJour.FirstOrDefault(v => v.Date == date)?.Count ?? 0);
            }

            return Json(viewModel);
        }
    }
}