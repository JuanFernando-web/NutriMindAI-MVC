using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NutriMindAI.Data;

namespace NutriMindAI.Controllers
{
    /// <summary>
    /// Módulo MVC: Generar Recomendaciones (sugerencias nutricionales).
    /// </summary>
    [Authorize]
    public class RecomendacionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecomendacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var recomendaciones = await _context.Recomendaciones.ToListAsync();
            return View(recomendaciones);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Aplicar()
        {
            // Aquí se podría copiar la recomendación seleccionada al plan alimenticio del día.
            TempData["Mensaje"] = "Recomendación aplicada a tu plan de hoy.";
            return RedirectToAction("Index", "PlanAlimenticio");
        }
    }
}
