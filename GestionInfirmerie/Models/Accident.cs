using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInfirmerie.Models
{
    public enum GraviteAccident
    {
        Legere,
        Moderee,
        Grave,
        Mortelle
    }

    public class Accident
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateAccident { get; set; }

        [Required]
        public required string LieuAccident { get; set; }

        [Required]
        public required string DescriptionAccident { get; set; }

        [Required]
        public GraviteAccident Gravite { get; set; }

        public string? PartieCorpsAffectee { get; set; }

        public bool ArretTravail { get; set; }

        public int? NombreJoursArret { get; set; }

        public string? MesuresPrises { get; set; }

        // Clé étrangère
        [Required]
        public int EmployeId { get; set; }

        [ForeignKey("EmployeId")]
        public Employe? Employe { get; set; }
    }
}