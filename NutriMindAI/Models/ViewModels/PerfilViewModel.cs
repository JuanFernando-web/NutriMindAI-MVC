using System.ComponentModel.DataAnnotations;

namespace NutriMindAI.Models.ViewModels
{
    public class PerfilViewModel
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? FotoPerfilUrl { get; set; }

        [Display(Name = "Edad")]
        [Range(1, 120)]
        public int? Edad { get; set; }

        [Display(Name = "Altura (cm)")]
        [Range(50, 250)]
        public double? AlturaCm { get; set; }

        [Display(Name = "Peso (kg)")]
        [Range(20, 300)]
        public double? PesoKg { get; set; }

        [Display(Name = "Objetivo")]
        public string? Objetivo { get; set; }

        [Display(Name = "Calorías objetivo diario")]
        [Range(500, 6000)]
        public int CaloriasObjetivoDiario { get; set; } = 2000;

        public bool NotificacionesActivas { get; set; } = true;
    }
}
