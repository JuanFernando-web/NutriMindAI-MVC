using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NutriMindAI.Models;
using NutriMindAI.Models.ViewModels;

namespace NutriMindAI.Controllers
{
    /// <summary>
    /// Módulo MVC: Autenticar Usuario (inicio de sesión y control de acceso)
    /// y Registrar Usuario (CRUD de usuarios).
    /// </summary>
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        // Pantalla de bienvenida / splash (logo + "Bienvenido de nuevo")
        [AllowAnonymous]
        public IActionResult Welcome()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Verifica primero si la cuenta fue deshabilitada por un Administrador
            var usuarioExistente = await _userManager.FindByEmailAsync(model.Email);
            if (usuarioExistente != null && !usuarioExistente.Activo)
            {
                ModelState.AddModelError(string.Empty, "Esta cuenta ha sido deshabilitada. Contacta a un administrador.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                var usuario = await _userManager.FindByEmailAsync(model.Email);
                if (usuario != null && await _userManager.IsInRoleAsync(usuario, Roles.Administrador))
                    return RedirectToAction("Usuarios", "Admin");

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Nombre = model.Nombre,
                Edad = model.Edad,
                PesoKg = model.PesoKg,
                Objetivo = model.Objetivo,
                FechaRegistro = DateTime.Now,
                Activo = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Todo usuario nuevo recibe el rol base "Usuario" (Módulo: Registrar Usuario)
                await _userManager.AddToRoleAsync(user, Roles.Usuario);

                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Welcome");
        }
    }
}
