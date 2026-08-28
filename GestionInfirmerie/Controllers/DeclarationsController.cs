using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInfirmerie.Data;
using GestionInfirmerie.Models;
using GestionInfirmerie.ViewModels;

namespace GestionInfirmerie.Controllers
{
    public class DeclarationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeclarationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Declarations/Nouvelle
        public async Task<IActionResult> Nouvelle()
        {
            var viewModel = new NouvelleDeclarationViewModel
            {
                ListeEmployes = await _context.Employes.ToListAsync()
            };
            return View(viewModel);
        }

        // POST: Declarations/Nouvelle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nouvelle(NouvelleDeclarationViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.ListeEmployes = await _context.Employes.ToListAsync();
                return View(vm);
            }

            switch (vm.Type)
            {
                case TypeDeclaration.Accident:
                    var accident = new Accident
                    {
                        DateAccident = vm.Date,
                        LieuAccident = vm.Lieu ?? "",
                        DescriptionAccident = vm.Description ?? "",
                        Gravite = vm.Gravite ?? GraviteAccident.Legere,
                        PartieCorpsAffectee = vm.PartieCorpsAffectee,
                        ArretTravail = vm.ArretTravail,
                        NombreJoursArret = vm.NombreJoursArret,
                        MesuresPrises = vm.MesuresPrises,
                        EmployeId = vm.EmployeId
                    };
                    _context.Accidents.Add(accident);
                    break;

                case TypeDeclaration.Incident:
                    var incident = new Incident
                    {
                        DateIncident = vm.Date,
                        LieuIncident = vm.Lieu ?? "",
                        Type = vm.TypeIncident ?? Models.TypeIncident.Autre,
                        DescriptionIncident = vm.Description ?? "",
                        ActionCorrective = vm.ActionCorrective,
                        Resolu = vm.Resolu,
                        EmployeId = vm.EmployeId
                    };
                    _context.Incidents.Add(incident);
                    break;

                case TypeDeclaration.VisiteMedicale:
                    var visite = new VisiteMedicale
                    {
                        DateVisite = vm.Date,
                        TypeVisite = vm.TypeVisite ?? Models.TypeVisite.VisitePeriodique,
                        MedecinTraitant = vm.MedecinTraitant ?? "",
                        Observations = vm.Description,
                        Aptitude = vm.Aptitude ?? AptitudeTravail.Apte,
                        ProchaineVisite = vm.ProchaineVisite,
                        TraitementPrescrit = vm.TraitementPrescrit,
                        EmployeId = vm.EmployeId
                    };
                    _context.VisitesMedicales.Add(visite);
                    break;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Déclaration enregistrée avec succès !";
            return RedirectToAction("Nouvelle");
        }
    }
}