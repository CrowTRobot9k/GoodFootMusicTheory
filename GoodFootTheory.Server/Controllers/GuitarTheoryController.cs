using Microsoft.AspNetCore.Mvc;

namespace GoodFootTheory.Server.Controllers
{
    public class GuitarTheoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
