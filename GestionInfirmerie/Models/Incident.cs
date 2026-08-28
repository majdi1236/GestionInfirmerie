using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInfirmerie.Models
{
    public enum TypeIncident
    {
        PresqueAccident,
        ConditionDangereuse,
        ComportementRisque,
        Autre
    }

    public class Incident
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateIncident { get; set; }

        [Required]
        public required string LieuIncident { get; set; }

        [Required]
        public TypeIncident Type { get; set; }

        [Required]
        public required string DescriptionIncident { get; set; }

        public string? ActionCorrective { get; set; }

        public bool Resolu { get; set; }

        // Clé étrangère
        [Required]
        public int EmployeId { get; set; }

        [ForeignKey("EmployeId")]
        public Employe? Employe { get; set; }
    }
}