using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInfirmerie.Models
{
    public enum TypeVisite
    {
        VisiteEmbauche,
        VisitePeriodique,
        VisiteReprise,
        VisiteSpontanee,
        VisiteSurveillanceParticuliere
    }

    public enum AptitudeTravail
    {
        Apte,
        ApteAvecReserves,
        InapteTemporaire,
        InapteDefinitif
    }

    public class VisiteMedicale
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateVisite { get; set; }

        [Required]
        public TypeVisite TypeVisite { get; set; }

        [Required]
        public required string MedecinTraitant { get; set; }

        public string? Observations { get; set; }

        [Required]
        public AptitudeTravail Aptitude { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ProchaineVisite { get; set; }

        public string? TraitementPrescrit { get; set; }

        // Clé étrangère
        [Required]
        public int EmployeId { get; set; }

        [ForeignKey("EmployeId")]
        public Employe? Employe { get; set; }
    }
}