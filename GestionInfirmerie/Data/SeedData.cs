using Microsoft.AspNetCore.Identity;
using GestionInfirmerie.Models;

namespace GestionInfirmerie.Data
{
    public static class SeedData
    {
        // ⚠️ MODIFIE ICI les identifiants des 2 comptes fixes de l'application
        private const string AdminEmail = "admin@infirmerie.com";
        private const string AdminPassword = "Admin@2026";
        private const string AdminNom = "Responsable Infirmerie";

        private const string InfirmierEmail = "infirmier@infirmerie.com";
        private const string InfirmierPassword = "Infirmier@2026";
        private const string InfirmierNom = "Infirmier(e)";

        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Infirmier" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await CreerUtilisateurSiNonExistant(userManager, AdminEmail, AdminPassword, AdminNom, "Admin");
            await CreerUtilisateurSiNonExistant(userManager, InfirmierEmail, InfirmierPassword, InfirmierNom, "Infirmier");
        }

        private static async Task CreerUtilisateurSiNonExistant(
            UserManager<ApplicationUser> userManager,
            string email, string password, string nomComplet, string role)
        {
            var existant = await userManager.FindByEmailAsync(email);

            if (existant == null)
            {
                var user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    NomComplet = nomComplet,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
            else
            {
                // Si le mot de passe a été changé dans le code, on le remet à jour automatiquement
                var token = await userManager.GeneratePasswordResetTokenAsync(existant);
                await userManager.ResetPasswordAsync(existant, token, password);
            }
        }
    }
}