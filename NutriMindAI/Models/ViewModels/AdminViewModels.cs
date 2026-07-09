namespace NutriMindAI.Models.ViewModels
{
    public class AdminUsuarioViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public string Rol { get; set; } = Roles.Usuario;
        public DateTime FechaRegistro { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsuarios { get; set; }
        public int UsuariosActivos { get; set; }
        public int TotalAlimentosGlobales { get; set; }
        public int TotalAlimentosPersonalizados { get; set; }
    }
}
