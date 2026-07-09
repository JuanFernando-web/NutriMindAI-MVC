namespace NutriMindAI.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string NombreUsuario { get; set; } = "Usuario";
        public string? FotoPerfilUrl { get; set; }

        public int CaloriasConsumidas { get; set; }
        public int CaloriasObjetivo { get; set; } = 2000;
        public int CaloriasDesayuno { get; set; }
        public int CaloriasAlmuerzo { get; set; }
        public int CaloriasRestantes => Math.Max(0, CaloriasObjetivo - CaloriasConsumidas);

        public int PorcentajeCompletado =>
            CaloriasObjetivo == 0 ? 0 : (int)Math.Min(100, Math.Round((double)CaloriasConsumidas / CaloriasObjetivo * 100));

        public double ProteinasGramos { get; set; }
        public double CarbohidratosGramos { get; set; }
        public double GrasasGramos { get; set; }

        public string ConsejoDelDia { get; set; } = "Mantén una alimentación balanceada y bebe suficiente agua.";

        // Vista previa de "Mi Progreso" embebida en el dashboard
        public List<string> DiasMini { get; set; } = new();
        public List<int> CaloriasPorDiaMini { get; set; } = new();
        public double PorcentajeProteinas { get; set; }
        public double PorcentajeCarbohidratos { get; set; }
        public double PorcentajeGrasas { get; set; }
    }
}
