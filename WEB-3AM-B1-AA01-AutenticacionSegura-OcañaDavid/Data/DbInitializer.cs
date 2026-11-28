using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using System.Linq; // Necesario para el .ToList()

namespace WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Crear los roles si no existen
            string[] roleNames = { "Administrador", "Cliente" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Crear el usuario Administrador inicial
            string adminEmail = "admin@taller.com";
            string adminPassword = "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(newAdmin, adminPassword);

                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Administrador");
                }
            }

            // 3. CONFIRMAR EL CORREO DE TODOS LOS USUARIOS
            // Esto es para que el bloqueo de cuenta funcione sin importar la página que uses
            var users = userManager.Users.ToList();
            foreach (var user in users)
            {
                if (!user.EmailConfirmed)
                {
                    var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    await userManager.ConfirmEmailAsync(user, token);
                }
            }
        }
    }
}