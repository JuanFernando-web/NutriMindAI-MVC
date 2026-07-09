using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NutriMindAI.Data;
using NutriMindAI.Models;
using NutriMindAI.Models.ViewModels;

namespace NutriMindAI.Controllers
{
    /// <summary>
    /// Endpoints exclusivos del rol Administrador:
    /// - Ver la lista global de usuarios registrados.
    /// - Gestionar (CRUD) el catálogo oficial de alimentos globales.
    /// - Habilitar / deshabilitar cuentas de usuario.
    /// </summary>
    [Authorize(Roles = Roles.Administrador)]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET /Admin/Usuarios -> lista global de usuarios registrados
        public async Task<IActionResult> Usuarios()
        {
            var usuarios = await _userManager.Users.OrderBy(u => u.Nombre).ToListAsync();
            var lista = new List<AdminUsuarioViewModel>();

            foreach (var u in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(u);
                lista.Add(new AdminUsuarioViewModel
                {
                    Id = u.Id,
                    Nombre = string.IsNullOrWhiteSpace(u.Nombre) ? "(Sin nombre)" : u.Nombre,
                    Email = u.Email ?? string.Empty,
                    Activo = u.Activo,
                    Rol = roles.FirstOrDefault() ?? Roles.Usuario,
                    FechaRegistro = u.FechaRegistro
                });
            }

            ViewBag.Dashboard = new AdminDashboardViewModel
            {
                TotalUsuarios = lista.Count,
                UsuariosActivos = lista.Count(u => u.Activo),
                TotalAlimentosGlobales = await _context.Alimentos.CountAsync(a => a.UsuarioId == null),
                TotalAlimentosPersonalizados = await _context.Alimentos.CountAsync(a => a.UsuarioId != null)
            };

            return View(lista);
        }

        // POST /Admin/HabilitarDeshabilitarUsuario -> habilita o deshabilita una cuenta
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HabilitarDeshabilitarUsuario(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            // Protección: un administrador no puede autodeshabilitarse
            if (usuario.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "No puedes deshabilitar tu propia cuenta.";
                return RedirectToAction(nameof(Usuarios));
            }

            usuario.Activo = !usuario.Activo;
            await _userManager.UpdateAsync(usuario);

            TempData["Mensaje"] = usuario.Activo
                ? $"La cuenta de {usuario.Nombre} fue habilitada."
                : $"La cuenta de {usuario.Nombre} fue deshabilitada.";

            return RedirectToAction(nameof(Usuarios));
        }

        // GET /Admin/Alimentos -> catálogo oficial (global) de alimentos
        public async Task<IActionResult> Alimentos(string? busqueda)
        {
            var query = _context.Alimentos.Where(a => a.UsuarioId == null);

            if (!string.IsNullOrWhiteSpace(busqueda))
                query = query.Where(a => a.Nombre.Contains(busqueda));

            var alimentos = await query.OrderBy(a => a.Nombre).ToListAsync();
            ViewBag.Busqueda = busqueda;
            return View(alimentos);
        }

        // GET /Admin/AlimentoCrear
        public IActionResult AlimentoCrear() => View(new Alimento());

        // POST /Admin/AlimentoCrear -> CRUD: Create (alimento global)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlimentoCrear(Alimento model)
        {
            if (!ModelState.IsValid) return View(model);

            model.UsuarioId = null; // Explícitamente global
            _context.Alimentos.Add(model);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"'{model.Nombre}' se agregó al catálogo global.";
            return RedirectToAction(nameof(Alimentos));
        }

        // GET /Admin/AlimentoEditar/5 -> CRUD: Read (para edición)
        public async Task<IActionResult> AlimentoEditar(int id)
        {
            var alimento = await _context.Alimentos.FirstOrDefaultAsync(a => a.Id == id && a.UsuarioId == null);
            if (alimento == null) return NotFound();
            return View(alimento);
        }

        // POST /Admin/AlimentoEditar -> CRUD: Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlimentoEditar(Alimento model)
        {
            if (!ModelState.IsValid) return View(model);

            var alimento = await _context.Alimentos.FirstOrDefaultAsync(a => a.Id == model.Id && a.UsuarioId == null);
            if (alimento == null) return NotFound();

            alimento.Nombre = model.Nombre;
            alimento.Porcion = model.Porcion;
            alimento.Calorias = model.Calorias;
            alimento.Proteinas = model.Proteinas;
            alimento.Carbohidratos = model.Carbohidratos;
            alimento.Grasas = model.Grasas;
            alimento.ImagenUrl = model.ImagenUrl;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"'{alimento.Nombre}' se actualizó correctamente.";
            return RedirectToAction(nameof(Alimentos));
        }

        // POST /Admin/AlimentoEliminar/5 -> CRUD: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlimentoEliminar(int id)
        {
            var alimento = await _context.Alimentos.FirstOrDefaultAsync(a => a.Id == id && a.UsuarioId == null);
            if (alimento == null) return NotFound();

            _context.Alimentos.Remove(alimento);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "Alimento eliminado del catálogo global.";
            return RedirectToAction(nameof(Alimentos));
        }
    }
}
