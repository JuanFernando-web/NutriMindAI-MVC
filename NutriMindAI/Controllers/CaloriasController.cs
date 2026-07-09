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
    /// Módulo MVC: Monitorear Nutrición (detalle de calorías consumidas y objetivo diario).
    /// </summary>
    [Authorize]
    public class CaloriasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CaloriasController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<DetalleCaloriasViewModel> ConstruirViewModelAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            var hoy = DateTime.Today;

            var consumo = await _context.ConsumosDiarios
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.UsuarioId == user!.Id && c.Fecha == hoy);

            return new DetalleCaloriasViewModel
            {
                CaloriasObjetivo = user?.CaloriasObjetivoDiario ?? 2000,
                CaloriasConsumidas = consumo?.CaloriasConsumidas ?? 0,
                CaloriasDesayuno = consumo?.Detalles.Where(d => d.Tipo == TipoComida.Desayuno).Sum(d => d.Calorias) ?? 0,
                CaloriasAlmuerzo = consumo?.Detalles.Where(d => d.Tipo == TipoComida.Almuerzo).Sum(d => d.Calorias) ?? 0,
                CaloriasCena = consumo?.Detalles.Where(d => d.Tipo == TipoComida.Cena).Sum(d => d.Calorias) ?? 0
            };
        }

        // Pantalla "Detalles de Calorías" (consumidas / desayuno / almuerzo / restante)
        public async Task<IActionResult> Detalle()
        {
            return View(await ConstruirViewModelAsync());
        }

        // Pantalla "Tu objetivo diario" (anillo de porcentaje completado)
        public async Task<IActionResult> Objetivo()
        {
            return View(await ConstruirViewModelAsync());
        }
    }
}
