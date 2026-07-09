using System.ComponentModel.DataAnnotations;

namespace NutriMindAI.Models
{
    /// <summary>
    /// Catálogo de alimentos. Si <see cref="UsuarioId"/> es NULL, el alimento
    /// es global/oficial (visible para todos y administrado por el rol
    /// Administrador). Si tiene un valor, es un alimento personalizado creado
    /// por ese usuario específico (pestaña "Mis comidas").
    /// </summary>
    public class Alimento
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Porción")]
        public string Porcion { get; set; } = "1 unidad";

        public int Calorias { get; set; }

        [Display(Name = "Proteínas (g)")]
        public double Proteinas { get; set; }

        [Display(Name = "Carbohidratos (g)")]
        public double Carbohidratos { get; set; }

        [Display(Name = "Grasas (g)")]
        public double Grasas { get; set; }

        public string? ImagenUrl { get; set; }

        /// <summary>
        /// NULL = alimento global del catálogo oficial (gestionado por el Administrador).
        /// Con valor = alimento privado, visible solo para ese usuario ("Mis comidas").
        /// </summary>
        public string? UsuarioId { get; set; }
        public ApplicationUser? Usuario { get; set; }

        public bool EsGlobal => UsuarioId == null;
    }
}
