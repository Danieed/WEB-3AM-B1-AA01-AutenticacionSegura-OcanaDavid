using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Models;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_OcañaDavid.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
