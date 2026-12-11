using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SistemaReservasHotel.Models;
using SistemaReservasHotel.Services;
using SistemaReservasHotel.ViewModels;
using System.Text;

namespace SistemaReservasHotel.Controllers
{
    public class CuentaController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<CuentaController> _logger;

        public CuentaController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService,
            ILogger<CuentaController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _logger = logger;
        }

        // GET: Cuenta/Registro
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View();
        }

        // POST: Cuenta/Registro
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = new ApplicationUser
            {
                UserName = modelo.Email,
                Email = modelo.Email,
                Nombre = modelo.Nombre
            };

            var resultado = await _userManager.CreateAsync(
                usuario,
                modelo.Password);

            if (resultado.Succeeded)
            {
                var resultadoRol = await _userManager.AddToRoleAsync(
                    usuario,
                    "Cliente");

                if (!resultadoRol.Succeeded)
                {
                    foreach (var error in resultadoRol.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    await _userManager.DeleteAsync(usuario);
                    return View(modelo);
                }

                await _signInManager.SignInAsync(
                    usuario,
                    isPersistent: false);

                return RedirectToAction("Index", "Home");
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(modelo);
        }

        // GET: Cuenta/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Cuenta/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel modelo,
            string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(modelo);

            var resultado = await _signInManager.PasswordSignInAsync(
                modelo.Email,
                modelo.Password,
                modelo.Recordarme,
                lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(
                "",
                "Correo electrónico o contraseña incorrectos.");

            return View(modelo);
        }

        // GET: Cuenta/Perfil
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Perfil()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return NotFound();

            var modelo = new PerfilViewModel
            {
                Nombre = usuario.Nombre,
                Email = usuario.Email ?? string.Empty
            };

            return View(modelo);
        }

        // POST: Cuenta/Perfil
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(PerfilViewModel modelo)
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
                return NotFound();

            modelo.Email = usuario.Email ?? string.Empty;

            if (!ModelState.IsValid)
                return View(modelo);

            usuario.Nombre = modelo.Nombre.Trim();

            var resultado = await _userManager.UpdateAsync(usuario);

            if (resultado.Succeeded)
            {
                TempData["Mensaje"] =
                    "Tu perfil se actualizó correctamente.";

                return RedirectToAction(nameof(Perfil));
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(modelo);
        }

        // GET: Cuenta/RecuperarPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult RecuperarPassword()
        {
            return View();
        }

        // POST: Cuenta/RecuperarPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecuperarPassword(
            RecuperarPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _userManager.FindByEmailAsync(modelo.Email);

            // No revelamos si el correo está registrado.
            if (usuario != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(
                    usuario);

                var tokenCodificado = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(token));

                // Dirección pública de la aplicación en GitHub Codespaces.
                var enlace = Url.Action(
                    nameof(RestablecerPassword),
                    "Cuenta",
                    new
                    {
                        email = usuario.Email,
                        token = tokenCodificado
                    },
                    protocol: "https",
                    host: "probable-capybara-r44gqxrvrp62p776-5121.app.github.dev"
                );

                if (!string.IsNullOrEmpty(enlace))
                {
                    var mensaje = $@"
                        <h2>Recuperación de contraseña</h2>
                        <p>Recibimos una solicitud para restablecer la contraseña
                        de tu cuenta del Sistema de Reservas.</p>
                        <p>Para crear una nueva contraseña, hacé clic en el siguiente enlace:</p>
                        <p>
                            <a href=""{enlace}"">Restablecer mi contraseña</a>
                        </p>
                        <p>Si no solicitaste este cambio, podés ignorar este correo.</p>
                    ";

                    try
                    {
                        await _emailService.EnviarAsync(
                            usuario.Email!,
                            "Recuperación de contraseña - Sistema de Reservas",
                            mensaje);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(
                            ex,
                            "No se pudo enviar el correo de recuperación.");
                    }
                }
            }

            return RedirectToAction(
                nameof(RecuperarPasswordConfirmacion));
        }

        // GET: Cuenta/RecuperarPasswordConfirmacion
        [HttpGet]
        [AllowAnonymous]
        public IActionResult RecuperarPasswordConfirmacion()
        {
            return View();
        }

        // GET: Cuenta/RestablecerPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult RestablecerPassword(
            string? email,
            string? token)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction(nameof(RecuperarPassword));
            }

            var modelo = new RestablecerPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(modelo);
        }

        // POST: Cuenta/RestablecerPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestablecerPassword(
            RestablecerPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _userManager.FindByEmailAsync(modelo.Email);

            if (usuario == null)
            {
                ModelState.AddModelError(
                    "",
                    "No se pudo restablecer la contraseña.");

                return View(modelo);
            }

            try
            {
                var tokenBytes = WebEncoders.Base64UrlDecode(modelo.Token);

                var tokenOriginal = Encoding.UTF8.GetString(tokenBytes);

                var resultado = await _userManager.ResetPasswordAsync(
                    usuario,
                    tokenOriginal,
                    modelo.NuevaPassword);

                if (resultado.Succeeded)
                {
                    TempData["Mensaje"] =
                        "Tu contraseña se restableció correctamente.";

                    return RedirectToAction(nameof(Login));
                }

                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            catch (FormatException)
            {
                ModelState.AddModelError(
                    "",
                    "El enlace de recuperación no es válido.");
            }

            return View(modelo);
        }

        // POST: Cuenta/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}