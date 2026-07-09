namespace NutriMindAI.Models
{
    /// <summary>
    /// Roles del sistema. Los valores de este enum se usan como nombres
    /// de rol en ASP.NET Core Identity (tabla AspNetRoles), de modo que
    /// se puedan usar tanto en [Authorize(Roles = "Administrador")] como
    /// en comprobaciones fuertemente tipadas en el código C#.
    /// </summary>
    public enum RolUsuario
    {
        Usuario,
        Administrador
    }

    public static class Roles
    {
        public const string Usuario = "Usuario";
        public const string Administrador = "Administrador";

        public static readonly string[] Todos = { Usuario, Administrador };
    }
}
