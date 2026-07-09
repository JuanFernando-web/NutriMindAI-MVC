namespace NutriMindAI.Models.ViewModels
{
    public class DetalleCaloriasViewModel
    {
        public int CaloriasConsumidas { get; set; }
        public int CaloriasObjetivo { get; set; } = 2000;
        public int CaloriasDesayuno { get; set; }
        public int CaloriasAlmuerzo { get; set; }
        public int CaloriasCena { get; set; }
        public int CaloriasRestantes => Math.Max(0, CaloriasObjetivo - CaloriasConsumidas);
        public int PorcentajeCompletado =>
            CaloriasObjetivo == 0 ? 0 : (int)Math.Min(100, Math.Round((double)CaloriasConsumidas / CaloriasObjetivo * 100));
        public string ConsejoDelDia { get; set; } = "Mantén una alimentación balanceada y bebe suficiente agua.";
    }
}
