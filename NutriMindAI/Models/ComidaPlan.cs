using System.ComponentModel.DataAnnotations;

namespace NutriMindAI.Models
{
    public enum TipoComida
    {
        Desayuno,
        Almuerzo,
        Cena,
        Snack
    }

    /// <summary>
    /// Una comida (desayuno/almuerzo/cena) dentro de un plan alimenticio.
    /// </summary>
    public class ComidaPlan
    {
        public int Id { get; set; }

        public int PlanAlimenticioId { get; set; }
        public PlanAlimenticio? PlanAlimenticio { get; set; }

        public TipoComida Tipo { get; set; }

        [Required, StringLength(200)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [DataType(DataType.Time)]
        public TimeSpan Hora { get; set; }

        public int Calorias { get; set; }

        public string? ImagenUrl { get; set; }
    }
}
