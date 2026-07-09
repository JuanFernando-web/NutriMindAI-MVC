namespace NutriMindAI.Models.ViewModels
{
    /// <summary>
    /// Fila de alimento mostrada en la pantalla "Registrar Comida",
    /// incluye si el usuario autenticado lo marcó como favorito.
    /// </summary>
    public class AlimentoListItemViewModel
    {
        public Alimento Alimento { get; set; } = null!;
        public bool EsFavorito { get; set; }
    }

    public class RegistrarComidaViewModel
    {
        public string Filtro { get; set; } = "Recientes"; // Recientes | Favoritos | MisComidas
        public string? Busqueda { get; set; }
        public List<AlimentoListItemViewModel> Alimentos { get; set; } = new();

        public int TotalCalorias { get; set; }
        public double TotalCarbohidratos { get; set; }
        public double TotalProteinas { get; set; }
        public double TotalGrasas { get; set; }
    }
}
