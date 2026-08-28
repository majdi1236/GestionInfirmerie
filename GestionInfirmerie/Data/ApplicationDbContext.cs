using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionInfirmerie.Models;

namespace GestionInfirmerie.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Employe> Employes { get; set; }
        public DbSet<Accident> Accidents { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<VisiteMedicale> VisitesMedicales { get; set; }
    }
}