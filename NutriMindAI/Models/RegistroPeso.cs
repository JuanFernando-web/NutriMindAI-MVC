namespace NutriMindAI.Models
{
    /// <summary>
    /// Historial de peso/altura del usuario, usado en la tabla de
    /// evolución física dentro de "Mi Progreso" (versión web).
    /// </summary>
    public class RegistroPeso
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Today;

        public double PesoKg { get; set; }

        public double? AlturaCm { get; set; }
    }
}
