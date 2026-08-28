using Microsoft.AspNetCore.Identity;

namespace GestionInfirmerie.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? NomComplet { get; set; }
    }
}