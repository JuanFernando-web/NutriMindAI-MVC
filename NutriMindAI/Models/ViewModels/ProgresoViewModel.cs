namespace NutriMindAI.Models.ViewModels
{
    public class ProgresoViewModel
    {
        public string Filtro { get; set; } = "Recientes";

        public List<string> Dias { get; set; } = new();
        public List<int> CaloriasPorDia { get; set; } = new();

        public double PorcentajeProteinas { get; set; }
        public double PorcentajeCarbohidratos { get; set; }
        public double PorcentajeGrasas { get; set; }

        public double GramosProteinas { get; set; }
        public double GramosCarbohidratos { get; set; }
        public double GramosGrasas { get; set; }

        public int RachaDiasConsecutivos { get; set; }

        public List<(DateTime Fecha, double PesoKg, double? AlturaCm)> HistorialPeso { get; set; } = new();
    }
}
