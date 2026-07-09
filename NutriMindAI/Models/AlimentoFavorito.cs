namespace NutriMindAI.Models
{
    /// <summary>
    /// Tabla intermedia que asocia un usuario con los alimentos que marcó
    /// como favoritos. Alimenta la pestaña "Favoritos" en Registrar Comida.
    /// </summary>
    public class AlimentoFavorito
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public int AlimentoId { get; set; }
        public Alimento? Alimento { get; set; }

        public DateTime FechaAgregado { get; set; } = DateTime.Now;
    }
}
