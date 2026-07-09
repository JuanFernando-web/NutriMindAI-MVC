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
    /// Módulo MVC: Registrar Consumo Alimenticio (CRUD de consumos diarios).
    /// Pantalla "Registrar Comida" con buscador de alimentos, favoritos y
    /// alimentos personalizados ("Mis comidas").
    /// </summary>
    [Authorize]
    public class ComidaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ComidaController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? busqueda, string filtro = "Recientes")
        {
            var user = await _userManager.GetUserAsync(User);
            var favoritoIds = await _context.AlimentosFavoritos
                .Where(f => f.UsuarioId == user!.Id)
                .Select(f => f.AlimentoId)
                .ToListAsync();

            IQueryable<Alimento> query;

            switch (filtro)
            {
                case "Favoritos":
                    // Endpoint: obtener la lista de alimentos favoritos del usuario autenticado
                    query = _context.Alimentos.Where(a => favoritoIds.Contains(a.Id));
                    break;
                case "MisComidas":
                    // Endpoint: obtener la lista de alimentos personalizados (UsuarioId == usuarioAutenticadoId)
                    query = _context.Alimentos.Where(a => a.UsuarioId == user!.Id);
                    break;
                default:
                    // "Recientes": catálogo global + alimentos propios
                    query = _context.Alimentos.Where(a => a.UsuarioId == null || a.UsuarioId == user!.Id);
                    break;
            }

            if (!string.IsNullOrWhiteSpace(busqueda))
                query = query.Where(a => a.Nombre.Contains(busqueda));

            var alimentos = await query.OrderBy(a => a.Nombre).ToListAsync();

            var vm = new RegistrarComidaViewModel
            {
                Filtro = filtro,
                Busqueda = busqueda,
                Alimentos = alimentos.Select(a => new AlimentoListItemViewModel
                {
                    Alimento = a,
                    EsFavorito = favoritoIds.Contains(a.Id)
                }).ToList()
            };

            return View(vm);
        }

        // Agrega un alimento al consumo diario de hoy (equivalente al botón "+")
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int alimentoId, TipoComida tipo = TipoComida.Desayuno, int cantidad = 1, string? returnUrl = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var alimento = await _context.Alimentos.FindAsync(alimentoId);
            if (alimento == null) return NotFound();

            var hoy = DateTime.Today;
            var consumo = await _context.ConsumosDiarios
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.UsuarioId == user!.Id && c.Fecha == hoy);

            if (consumo == null)
            {
                consumo = new ConsumoDiario { UsuarioId = user!.Id, Fecha = hoy };
                _context.ConsumosDiarios.Add(consumo);
                await _context.SaveChangesAsync();
            }

            _context.ConsumosDetalle.Add(new ConsumoDetalle
            {
                ConsumoDiarioId = consumo.Id,
                AlimentoId = alimento.Id,
                Tipo = tipo,
                Cantidad = cantidad,
                Calorias = alimento.Calorias * cantidad,
                Proteinas = alimento.Proteinas * cantidad,
                Carbohidratos = alimento.Carbohidratos * cantidad,
                Grasas = alimento.Grasas * cantidad
            });

            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index));
        }

        // ---------------------------------------------------------------
        // FAVORITOS (tabla intermedia AlimentosFavoritos)
        // ---------------------------------------------------------------

        // Endpoint: agregar un alimento a favoritos ("dar like")
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgregarFavorito(int alimentoId, string? filtro, string? busqueda, string? returnUrl = null)
        {
            var user = await _userManager.GetUserAsync(User);

            var yaExiste = await _context.AlimentosFavoritos
                .AnyAsync(f => f.UsuarioId == user!.Id && f.AlimentoId == alimentoId);

            if (!yaExiste)
            {
                _context.AlimentosFavoritos.Add(new AlimentoFavorito
                {
                    UsuarioId = user!.Id,
                    AlimentoId = alimentoId
                });
                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index), new { filtro = filtro ?? "Recientes", busqueda });
        }

        // Endpoint: eliminar un alimento de favoritos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuitarFavorito(int alimentoId, string? filtro, string? busqueda, string? returnUrl = null)
        {
            var user = await _userManager.GetUserAsync(User);

            var favorito = await _context.AlimentosFavoritos
                .FirstOrDefaultAsync(f => f.UsuarioId == user!.Id && f.AlimentoId == alimentoId);

            if (favorito != null)
            {
                _context.AlimentosFavoritos.Remove(favorito);
                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index), new { filtro = filtro ?? "Favoritos", busqueda });
        }

        // ---------------------------------------------------------------
        // MIS COMIDAS (alimentos personalizados, Alimento.UsuarioId != null)
        // ---------------------------------------------------------------

        // GET: formulario para crear un alimento personalizado
        public IActionResult CrearPersonalizado(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new Alimento());
        }

        // Endpoint: crear un alimento personalizado (CRUD básico privado)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearPersonalizado(Alimento model, string? returnUrl = null)
        {
            ModelState.Remove(nameof(Alimento.UsuarioId));
            if (!ModelState.IsValid)
            {
                ViewBag.ReturnUrl = returnUrl;
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            var alimento = new Alimento
            {
                Nombre = model.Nombre,
                Porcion = model.Porcion,
                Calorias = model.Calorias,
                Proteinas = model.Proteinas,
                Carbohidratos = model.Carbohidratos,
                Grasas = model.Grasas,
                ImagenUrl = model.ImagenUrl,
                UsuarioId = user!.Id // Privado: solo visible para este usuario
            };

            _context.Alimentos.Add(alimento);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"'{alimento.Nombre}' se agregó a Mis comidas.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction(nameof(Index), new { filtro = "MisComidas" });
        }

        // Endpoint: eliminar un alimento personalizado propio
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarPersonalizado(int alimentoId)
        {
            var user = await _userManager.GetUserAsync(User);

            var alimento = await _context.Alimentos
                .FirstOrDefaultAsync(a => a.Id == alimentoId && a.UsuarioId == user!.Id);

            if (alimento != null)
            {
                _context.Alimentos.Remove(alimento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { filtro = "MisComidas" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar()
        {
            // Confirma el registro del día (botón "Total ... check verde")
            return RedirectToAction("Index", "Home");
        }
    }
}
