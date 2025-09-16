using Microsoft.AspNetCore.Mvc;

namespace Lojabrinquedo.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
