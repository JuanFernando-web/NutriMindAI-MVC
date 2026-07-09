using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NutriMindAI.Data;
using NutriMindAI.Models;
using NutriMindAI.Models.ViewModels;

namespace NutriMindAI.Controllers
{
    /// <summary>
    /// Módulo MVC: Gestionar Perfil (visualización y edición) y
    /// Administrar Configuración (preferencias del usuario).
    /// </summary>
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public PerfilController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var vm = new PerfilViewModel
            {
                Nombre = user.Nombre,
                Email = user.Email ?? string.Empty,
                FotoPerfilUrl = user.FotoPerfilUrl,
                Edad = user.Edad,
                AlturaCm = user.AlturaCm,
                PesoKg = user.PesoKg,
                Objetivo = user.Objetivo,
                CaloriasObjetivoDiario = user.CaloriasObjetivoDiario
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PerfilViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            user.Nombre = model.Nombre;
            user.Edad = model.Edad;
            user.AlturaCm = model.AlturaCm;
            user.PesoKg = model.PesoKg;
            user.Objetivo = model.Objetivo;
            user.CaloriasObjetivoDiario = model.CaloriasObjetivoDiario;

            await _userManager.UpdateAsync(user);

            if (model.PesoKg.HasValue)
            {
                _context.RegistrosPeso.Add(new RegistroPeso
                {
                    UsuarioId = user.Id,
                    Fecha = DateTime.Today,
                    PesoKg = model.PesoKg.Value,
                    AlturaCm = model.AlturaCm
                });
                await _context.SaveChangesAsync();
            }

            TempData["Mensaje"] = "Perfil actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
