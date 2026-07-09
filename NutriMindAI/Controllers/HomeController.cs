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
    /// Módulo MVC: Monitorear Nutrición (dashboard / pantalla de inicio).
    /// Combina el resumen de calorías, objetivo diario y una vista previa
    /// del progreso semanal en una sola pantalla (versión web de escritorio).
    /// </summary>
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            var hoy = DateTime.Today;
            var consumoHoy = await _context.ConsumosDiarios
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.UsuarioId == user.Id && c.Fecha == hoy);

            var inicioSemana = hoy.AddDays(-6);
            var consumosSemana = await _context.ConsumosDiarios
                .Include(c => c.Detalles)
                .Where(c => c.UsuarioId == user.Id && c.Fecha >= inicioSemana)
                .ToListAsync();

            var dias = new List<string>();
            var caloriasPorDia = new List<int>();
            for (var d = inicioSemana; d <= hoy; d = d.AddDays(1))
            {
                dias.Add(d.ToString("ddd").Substring(0, 1).ToUpper());
                caloriasPorDia.Add(consumosSemana.FirstOrDefault(c => c.Fecha == d)?.CaloriasConsumidas ?? 0);
            }

            var totalProteinas = consumosSemana.Sum(c => c.ProteinasTotales);
            var totalCarbohidratos = consumosSemana.Sum(c => c.CarbohidratosTotales);
            var totalGrasas = consumosSemana.Sum(c => c.GrasasTotales);
            var totalGramos = totalProteinas + totalCarbohidratos + totalGrasas;

            var vm = new DashboardViewModel
            {
                NombreUsuario = string.IsNullOrWhiteSpace(user.Nombre) ? "Usuario" : user.Nombre,
                FotoPerfilUrl = user.FotoPerfilUrl,
                CaloriasObjetivo = user.CaloriasObjetivoDiario,
                CaloriasConsumidas = consumoHoy?.CaloriasConsumidas ?? 0,
                CaloriasDesayuno = consumoHoy?.Detalles.Where(d => d.Tipo == TipoComida.Desayuno).Sum(d => d.Calorias) ?? 0,
                CaloriasAlmuerzo = consumoHoy?.Detalles.Where(d => d.Tipo == TipoComida.Almuerzo).Sum(d => d.Calorias) ?? 0,
                ProteinasGramos = consumoHoy?.ProteinasTotales ?? 0,
                CarbohidratosGramos = consumoHoy?.CarbohidratosTotales ?? 0,
                GrasasGramos = consumoHoy?.GrasasTotales ?? 0,
                DiasMini = dias,
                CaloriasPorDiaMini = caloriasPorDia,
                PorcentajeProteinas = totalGramos == 0 ? 0 : Math.Round(totalProteinas / totalGramos * 100, 0),
                PorcentajeCarbohidratos = totalGramos == 0 ? 0 : Math.Round(totalCarbohidratos / totalGramos * 100, 0),
                PorcentajeGrasas = totalGramos == 0 ? 0 : Math.Round(totalGrasas / totalGramos * 100, 0)
            };

            return View(vm);
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }
    }
}
