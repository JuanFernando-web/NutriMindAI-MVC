using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NutriMindAI.Models;

namespace NutriMindAI.Data
{
    /// <summary>
    /// Inicializa la base de datos: aplica migraciones, crea los roles del
    /// sistema, un usuario Administrador por defecto, y precarga el catálogo
    /// de alimentos y recomendaciones que aparecen en el diseño.
    /// </summary>
    public static class SeedData
    {
        public const string AdminEmailPorDefecto = "admin@nutrimind.ai";
        public const string AdminPasswordPorDefecto = "Admin123!";

        public static async Task InitializeAsync(
            ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            await context.Database.MigrateAsync();

            // 1. Roles del sistema (Usuario, Administrador)
            foreach (var rol in Roles.Todos)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }

            // 2. Usuario Administrador por defecto (solo si no existe ninguno)
            if (!await userManager.GetUsersInRoleAsync(Roles.Administrador).ContinueWith(t => t.Result.Any()))
            {
                var admin = await userManager.FindByEmailAsync(AdminEmailPorDefecto);
                if (admin == null)
                {
                    admin = new ApplicationUser
                    {
                        UserName = AdminEmailPorDefecto,
                        Email = AdminEmailPorDefecto,
                        Nombre = "Administrador NutriMind",
                        Activo = true,
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(admin, AdminPasswordPorDefecto);
                }
                await userManager.AddToRoleAsync(admin, Roles.Administrador);
            }

            // 3. Catálogo global de alimentos (UsuarioId = null)
            if (!await context.Alimentos.AnyAsync())
            {
                context.Alimentos.AddRange(
                    new Alimento { Nombre = "Arroz blanco", Porcion = "1 taza", Calorias = 206, Carbohidratos = 45, Proteinas = 4, Grasas = 0.4 },
                    new Alimento { Nombre = "Pechuga de pollo", Porcion = "100 g", Calorias = 165, Proteinas = 31, Carbohidratos = 0, Grasas = 3.6 },
                    new Alimento { Nombre = "Huevo entero", Porcion = "1 unidad", Calorias = 78, Proteinas = 6, Carbohidratos = 0.6, Grasas = 5 },
                    new Alimento { Nombre = "Manzana", Porcion = "1 unidad", Calorias = 52, Carbohidratos = 14, Proteinas = 0.3, Grasas = 0.2 },
                    new Alimento { Nombre = "Avena con frutas", Porcion = "1 taza", Calorias = 350, Carbohidratos = 60, Proteinas = 10, Grasas = 6 },
                    new Alimento { Nombre = "Ensalada de atún con aguacate", Porcion = "1 plato", Calorias = 300, Proteinas = 25, Carbohidratos = 10, Grasas = 15 },
                    new Alimento { Nombre = "Batido de proteína natural", Porcion = "1 vaso", Calorias = 250, Proteinas = 30, Carbohidratos = 15, Grasas = 5 },
                    new Alimento { Nombre = "Ensalada de garbanzos", Porcion = "1 plato", Calorias = 320, Proteinas = 14, Carbohidratos = 40, Grasas = 8 },
                    new Alimento { Nombre = "Salmón al horno con vegetales", Porcion = "1 plato", Calorias = 450, Proteinas = 35, Carbohidratos = 20, Grasas = 22 },
                    new Alimento { Nombre = "Crudités con hummus", Porcion = "1 porción", Calorias = 250, Proteinas = 8, Carbohidratos = 25, Grasas = 12 }
                );
                await context.SaveChangesAsync();
            }

            if (!await context.Recomendaciones.AnyAsync())
            {
                context.Recomendaciones.AddRange(
                    new Recomendacion { Titulo = "Batido de proteína natural", Descripcion = "Alto en proteínas", Calorias = 250 },
                    new Recomendacion { Titulo = "Ensalada de garbanzos", Descripcion = "Rica en fibra y proteínas", Calorias = 320 },
                    new Recomendacion { Titulo = "Salmón al horno con vegetales", Descripcion = "Rico en Omega-3", Calorias = 450 },
                    new Recomendacion { Titulo = "Crudités con Hummus", Descripcion = "Snack ligero y saludable", Calorias = 250 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
