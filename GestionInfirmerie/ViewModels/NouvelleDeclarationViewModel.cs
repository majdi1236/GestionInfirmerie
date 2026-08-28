using System.ComponentModel.DataAnnotations;
using GestionInfirmerie.Models;

namespace GestionInfirmerie.ViewModels
{
    public enum TypeDeclaration
    {
        [Display(Name = "Accident")]
        Accident,
        [Display(Name = "Incident")]
        Incident,
        [Display(Name = "Visite Médicale annuel")]
        VisiteMedicale
    }

    public class NouvelleDeclarationViewModel
    {
        [Required(ErrorMessage = "Veuillez choisir un type de déclaration")]
        public TypeDeclaration Type { get; set; }

        [Required(ErrorMessage = "Veuillez sélectionner un employé")]
        public int EmployeId { get; set; }

        public List<Employe>? ListeEmployes { get; set; }

        // Champs communs
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        public string? Lieu { get; set; }
        public string? Description { get; set; }

        // Champs spécifiques Accident
        public GraviteAccident? Gravite { get; set; }
        public string? PartieCorpsAffectee { get; set; }
        public bool ArretTravail { get; set; }
        public int? NombreJoursArret { get; set; }
        public string? MesuresPrises { get; set; }

        // Champs spécifiques Incident
        public GestionInfirmerie.Models.TypeIncident? TypeIncident { get; set; }
        public string? ActionCorrective { get; set; }
        public bool Resolu { get; set; }

        // Champs spécifiques Visite Médicale
        public GestionInfirmerie.Models.TypeVisite? TypeVisite { get; set; }
        public string? MedecinTraitant { get; set; }
        public AptitudeTravail? Aptitude { get; set; }
        public DateTime? ProchaineVisite { get; set; }
        public string? TraitementPrescrit { get; set; }
    }
}