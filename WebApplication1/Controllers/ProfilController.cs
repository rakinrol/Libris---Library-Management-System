using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProfilController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}