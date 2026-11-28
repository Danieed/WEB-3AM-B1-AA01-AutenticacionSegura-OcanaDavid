using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Por favor, ingresa tu correo y contraseña.";
                return View();
            }

            string cookieName = "Fallos_" + email.Replace("@", "_").Replace(".", "_");
            int fallos = 0;

            // LEER LA COOKIE
            if (Request.Cookies.TryGetValue(cookieName, out string valor))
            {
                int.TryParse(valor, out fallos);
            }

            // BLOQUEO POR COOKIE (Si ya tiene 5 fallos, no lo dejamos ni intentar)
            if (fallos >= 5)
            {
                ViewBag.Error = "La cuenta está bloqueada temporalmente por superar los 5 intentos fallidos. Espera 5 minutos.";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ViewBag.Error = "Intento de inicio de sesión no válido.";
                return View();
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

            if (isPasswordValid)
            {
                // Si entra, borramos la cookie de fallos
                Response.Cookies.Delete(cookieName);
                await _signInManager.SignInAsync(user, rememberMe);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // SUMAR FALLO Y GUARDAR EN COOKIE (Dura 5 minutos)
                fallos++;
                Response.Cookies.Append(cookieName, fallos.ToString(), new CookieOptions
                {
                    Expires = DateTime.Now.AddMinutes(5),
                    HttpOnly = true
                });

                if (fallos >= 5)
                {
                    ViewBag.Error = "La cuenta está bloqueada temporalmente por superar los 5 intentos fallidos. Espera 5 minutos.";
                }
                else
                {
                    ViewBag.Error = $"Intento de inicio de sesión no válido. Llevas {fallos} de 5 intentos.";
                }

                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}