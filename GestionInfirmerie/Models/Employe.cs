using System.ComponentModel.DataAnnotations;

namespace GestionInfirmerie.Models
{
    public class Employe
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        public required string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public required string Prenom { get; set; }

        [Required]
        public required string Matricule { get; set; }  // numéro d'employé unique

        [Required]
        public required string Departement { get; set; }

        [Required]
        public required string Poste { get; set; }

        [Phone]
        public string? Telephone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateEmbauche { get; set; }

        // Navigation properties
        public ICollection<Accident>? Accidents { get; set; }
        public ICollection<Incident>? Incidents { get; set; }
        public ICollection<VisiteMedicale>? VisitesMedicales { get; set; }
    }
}