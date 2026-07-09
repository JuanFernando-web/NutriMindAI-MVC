namespace NutriMindAI.Models
{
    /// <summary>
    /// Agrupa todos los alimentos consumidos por un usuario en un día.
    /// Módulo MVC: Registrar Consumo Alimenticio / Monitorear Nutrición.
    /// </summary>
    public class ConsumoDiario
    {
        public int Id { get; set; }

        public string UsuarioId { get; set; } = string.Empty;
        public ApplicationUser? Usuario { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Today;

        public ICollection<ConsumoDetalle> Detalles { get; set; } = new List<ConsumoDetalle>();

        public int CaloriasConsumidas => Detalles.Sum(d => d.Calorias);
        public double ProteinasTotales => Detalles.Sum(d => d.Proteinas);
        public double CarbohidratosTotales => Detalles.Sum(d => d.Carbohidratos);
        public double GrasasTotales => Detalles.Sum(d => d.Grasas);
    }

    /// <summary>
    /// Un alimento específico registrado dentro del consumo diario.
    /// </summary>
    public class ConsumoDetalle
    {
        public int Id { get; set; }

        public int ConsumoDiarioId { get; set; }
        public ConsumoDiario? ConsumoDiario { get; set; }

        public int AlimentoId { get; set; }
        public Alimento? Alimento { get; set; }

        public TipoComida Tipo { get; set; }

        public int Cantidad { get; set; } = 1;

        public int Calorias { get; set; }
        public double Proteinas { get; set; }
        public double Carbohidratos { get; set; }
        public double Grasas { get; set; }

        public DateTime HoraRegistro { get; set; } = DateTime.Now;
    }
}
