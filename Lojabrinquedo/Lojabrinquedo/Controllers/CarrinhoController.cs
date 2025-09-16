using Microsoft.AspNetCore.Mvc;

namespace Lojabrinquedo.Controllers
{
    public class CarrinhoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
