using System.ComponentModel.DataAnnotations;

namespace NutriMindAI.Models
{
    /// <summary>
    /// Plan alimenticio de un día para un usuario.
    /// Módulo MVC: Planificar Alimentación (CRUD de planes alimenticios).
    /// </summary>
    public class PlanAlimenticio
    {
        public int Id { get; set; }

        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        [Display(Name = "Fecha")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        public ICollection<ComidaPlan> Comidas { get; set; } = new List<ComidaPlan>();

        public int CaloriasTotales => Comidas.Sum(c => c.Calorias);
    }
}
