using Microsoft.AspNetCore.Identity;
using SistemaReservasHotel.Models;

namespace SistemaReservasHotel.Data
{
    public static class IdentitySeeder
    {
        public static async Task Inicializar(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = services.GetRequiredService<IConfiguration>();

            // Crear roles
            string[] roles = { "Administrador", "Cliente" };

            foreach (var rol in roles)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    var resultadoRol = await roleManager.CreateAsync(
                        new IdentityRole(rol));

                    if (!resultadoRol.Succeeded)
                    {
                        throw new Exception(
                            "No se pudo crear el rol " + rol + ": " +
                            string.Join(", ", resultadoRol.Errors.Select(e => e.Description)));
                    }
                }
            }

            // Obtener datos del administrador desde la configuración
            var emailAdmin = configuration["AdminInicial:Email"];
            var passwordAdmin = configuration["AdminInicial:Password"];

            if (string.IsNullOrWhiteSpace(emailAdmin) ||
                string.IsNullOrWhiteSpace(passwordAdmin))
            {
                return;
            }

            // Buscar si el administrador ya existe
            var administrador = await userManager.FindByEmailAsync(emailAdmin);

            if (administrador == null)
            {
                administrador = new ApplicationUser
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    Nombre = "Administrador",
                    EmailConfirmed = true
                };

                var resultado = await userManager.CreateAsync(
                    administrador, passwordAdmin);

                if (!resultado.Succeeded)
                {
                    throw new Exception(
                        "No se pudo crear el administrador inicial: " +
                        string.Join(", ", resultado.Errors.Select(e => e.Description)));
                }
            }

            // Asignar rol Administrador
            if (!await userManager.IsInRoleAsync(administrador, "Administrador"))
            {
                var resultadoAsignacion = await userManager.AddToRoleAsync(
                    administrador, "Administrador");

                if (!resultadoAsignacion.Succeeded)
                {
                    throw new Exception(
                        "No se pudo asignar el rol Administrador: " +
                        string.Join(", ", resultadoAsignacion.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}