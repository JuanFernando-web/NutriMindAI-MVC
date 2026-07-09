namespace NutriMindAI.Models
{
    /// <summary>
    /// Sugerencia nutricional mostrada al usuario.
    /// Módulo MVC: Generar Recomendaciones.
    /// </summary>
    public class Recomendacion
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public int Calorias { get; set; }

        public string? ImagenUrl { get; set; }

        public string? UsuarioId { get; set; }
    }
}
