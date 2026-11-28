using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Linq;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Controllers
{
    [Authorize(Roles = "Administrador")] // Solo el admin puede entrar aquí
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: /Admin/Usuarios
        public IActionResult Usuarios()
        {
            var usuarios = _userManager.Users.ToList();
            return View(usuarios);
        }

        // POST: /Admin/CambiarEstado
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                if (user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.Now)
                {
                    // Habilitar
                    user.LockoutEnd = null;
                }
                else
                {
                    // Deshabilitar (por 100 años)
                    user.LockoutEnd = DateTimeOffset.Now.AddYears(100);
                }
                await _userManager.UpdateAsync(user);
                TempData["Mensaje"] = "Estado actualizado correctamente.";
            }
            return RedirectToAction(nameof(Usuarios));
        }

        // POST: /Admin/CambiarRol
        [HttpPost]
        public async Task<IActionResult> CambiarRol(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                if (await _userManager.IsInRoleAsync(user, "Administrador"))
                {
                    await _userManager.RemoveFromRoleAsync(user, "Administrador");
                    await _userManager.AddToRoleAsync(user, "Cliente");
                }
                else
                {
                    await _userManager.RemoveFromRoleAsync(user, "Cliente");
                    await _userManager.AddToRoleAsync(user, "Administrador");
                }
                TempData["Mensaje"] = "Rol actualizado correctamente.";
            }
            return RedirectToAction(nameof(Usuarios));
        }
    }
}