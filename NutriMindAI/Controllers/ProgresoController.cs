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
    /// Módulo MVC: Analizar Progreso (estadísticas y evolución nutricional).
    /// </summary>
    [Authorize]
    public class ProgresoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProgresoController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string filtro = "Recientes", string rango = "Semana")
        {
            var user = await _userManager.GetUserAsync(User);

            var diasHaciaAtras = rango switch
            {
                "Mes" => 29,
                "Año" => 364,
                _ => 6
            };

            var inicio = DateTime.Today.AddDays(-diasHaciaAtras);
            var consumos = await _context.ConsumosDiarios
                .Include(c => c.Detalles)
                .Where(c => c.UsuarioId == user!.Id && c.Fecha >= inicio)
                .OrderBy(c => c.Fecha)
                .ToListAsync();

            var dias = new List<string>();
            var calorias = new List<int>();
            var formatoEtiqueta = rango == "Semana" ? "ddd" : "dd/MM";
            for (var d = inicio; d <= DateTime.Today; d = d.AddDays(1))
            {
                dias.Add(rango == "Semana" ? d.ToString("ddd").Substring(0, 1).ToUpper() : d.ToString(formatoEtiqueta));
                var consumoDelDia = consumos.FirstOrDefault(c => c.Fecha == d);
                calorias.Add(consumoDelDia?.CaloriasConsumidas ?? 0);
            }

            var totalProteinas = consumos.Sum(c => c.ProteinasTotales);
            var totalCarbohidratos = consumos.Sum(c => c.CarbohidratosTotales);
            var totalGrasas = consumos.Sum(c => c.GrasasTotales);
            var totalGramos = totalProteinas + totalCarbohidratos + totalGrasas;

            var historialPeso = await _context.RegistrosPeso
                .Where(r => r.UsuarioId == user!.Id)
                .OrderByDescending(r => r.Fecha)
                .Take(6)
                .ToListAsync();

            var vm = new ProgresoViewModel
            {
                Filtro = filtro,
                Dias = dias,
                CaloriasPorDia = calorias,
                GramosProteinas = Math.Round(totalProteinas, 0),
                GramosCarbohidratos = Math.Round(totalCarbohidratos, 0),
                GramosGrasas = Math.Round(totalGrasas, 0),
                PorcentajeProteinas = totalGramos == 0 ? 0 : Math.Round(totalProteinas / totalGramos * 100, 0),
                PorcentajeCarbohidratos = totalGramos == 0 ? 0 : Math.Round(totalCarbohidratos / totalGramos * 100, 0),
                PorcentajeGrasas = totalGramos == 0 ? 0 : Math.Round(totalGrasas / totalGramos * 100, 0),
                RachaDiasConsecutivos = consumos.Count(c => c.CaloriasConsumidas > 0),
                HistorialPeso = historialPeso.Select(r => (r.Fecha, r.PesoKg, r.AlturaCm)).ToList()
            };

            ViewBag.Rango = rango;
            return View(vm);
        }
    }
}
