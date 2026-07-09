using Microsoft.AspNetCore.Identity;

namespace NutriMindAI.Models
{
    /// <summary>
    /// Usuario de la aplicación. Extiende IdentityUser para aprovechar
    /// la autenticación y control de acceso de ASP.NET Core Identity
    /// (Módulo MVC: Autenticar Usuario / Registrar Usuario).
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public string Nombre { get; set; } = string.Empty;

        public int? Edad { get; set; }

        public double? AlturaCm { get; set; }

        public double? PesoKg { get; set; }

        public string? Objetivo { get; set; } = "Bajar de peso";

        public int CaloriasObjetivoDiario { get; set; } = 2000;

        public string? FotoPerfilUrl { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        /// <summary>
        /// Controla si la cuenta puede iniciar sesión. El Administrador
        /// puede deshabilitar cuentas desde el panel de administración
        /// sin necesidad de eliminarlas.
        /// </summary>
        public bool Activo { get; set; } = true;

        // Navegación
        public ICollection<PlanAlimenticio> PlanesAlimenticios { get; set; } = new List<PlanAlimenticio>();
        public ICollection<ConsumoDiario> ConsumosDiarios { get; set; } = new List<ConsumoDiario>();
    }
}
