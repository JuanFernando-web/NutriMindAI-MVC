using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NutriMindAI.Data;
using NutriMindAI.Models;

namespace NutriMindAI.Controllers
{
    /// <summary>
    /// Módulo MVC: Planificar Alimentación (CRUD de planes alimenticios).
    /// </summary>
    [Authorize]
    public class PlanAlimenticioController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PlanAlimenticioController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Pantalla "Plan Alimenticio": muestra el plan del día seleccionado
        // junto con el panel de búsqueda/registro de alimentos (vista dividida web).
        public async Task<IActionResult> Index(DateTime? fecha, string? busqueda, string filtro = "Recientes")
        {
            var user = await _userManager.GetUserAsync(User);
            var diaSeleccionado = (fecha ?? DateTime.Today).Date;

            var plan = await _context.PlanesAlimenticios
                .Include(p => p.Comidas)
                .FirstOrDefaultAsync(p => p.UsuarioId == user!.Id && p.Fecha == diaSeleccionado);

            if (plan == null)
            {
                // Crea un plan vacío por defecto para el día seleccionado
                plan = new PlanAlimenticio { UsuarioId = user!.Id, Fecha = diaSeleccionado };
            }

            var favoritoIds = await _context.AlimentosFavoritos
                .Where(f => f.UsuarioId == user!.Id)
                .Select(f => f.AlimentoId)
                .ToListAsync();

            IQueryable<Alimento> alimentosQuery;
            switch (filtro)
            {
                case "Favoritos":
                    alimentosQuery = _context.Alimentos.Where(a => favoritoIds.Contains(a.Id));
                    break;
                case "MisComidas":
                    alimentosQuery = _context.Alimentos.Where(a => a.UsuarioId == user!.Id);
                    break;
                default:
                    alimentosQuery = _context.Alimentos.Where(a => a.UsuarioId == null || a.UsuarioId == user!.Id);
                    break;
            }

            if (!string.IsNullOrWhiteSpace(busqueda))
                alimentosQuery = alimentosQuery.Where(a => a.Nombre.Contains(busqueda));

            var alimentos = await alimentosQuery.OrderBy(a => a.Nombre).Take(30).ToListAsync();

            ViewBag.Fecha = diaSeleccionado;
            ViewBag.Alimentos = alimentos;
            ViewBag.FavoritoIds = favoritoIds;
            ViewBag.Busqueda = busqueda;
            ViewBag.Filtro = filtro;
            return View(plan);
        }

        // GET: PlanAlimenticio/Editar?fecha=...
        public async Task<IActionResult> Editar(DateTime? fecha)
        {
            var user = await _userManager.GetUserAsync(User);
            var diaSeleccionado = (fecha ?? DateTime.Today).Date;

            var plan = await _context.PlanesAlimenticios
                .Include(p => p.Comidas)
                .FirstOrDefaultAsync(p => p.UsuarioId == user!.Id && p.Fecha == diaSeleccionado);

            if (plan == null)
            {
                plan = new PlanAlimenticio { UsuarioId = user!.Id, Fecha = diaSeleccionado };
                _context.PlanesAlimenticios.Add(plan);
                await _context.SaveChangesAsync();
            }

            return View(plan);
        }

        // POST: agrega o actualiza una comida dentro del plan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarComida(int planAlimenticioId, TipoComida tipo, string descripcion, TimeSpan hora, int calorias)
        {
            var comidaExistente = await _context.ComidasPlan
                .FirstOrDefaultAsync(c => c.PlanAlimenticioId == planAlimenticioId && c.Tipo == tipo);

            if (comidaExistente != null)
            {
                comidaExistente.Descripcion = descripcion;
                comidaExistente.Hora = hora;
                comidaExistente.Calorias = calorias;
            }
            else
            {
                _context.ComidasPlan.Add(new ComidaPlan
                {
                    PlanAlimenticioId = planAlimenticioId,
                    Tipo = tipo,
                    Descripcion = descripcion,
                    Hora = hora,
                    Calorias = calorias
                });
            }

            await _context.SaveChangesAsync();

            var plan = await _context.PlanesAlimenticios.FindAsync(planAlimenticioId);
            return RedirectToAction(nameof(Index), new { fecha = plan!.Fecha });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarComida(int id, DateTime fecha)
        {
            var comida = await _context.ComidasPlan.FindAsync(id);
            if (comida != null)
            {
                _context.ComidasPlan.Remove(comida);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index), new { fecha });
        }
    }
}
