using Lojabrinquedo.Models;
using Microsoft.AspNetCore.Mvc;
using Lojabrinquedo.Repositorio;
using System.Diagnostics;

namespace Lojabrinquedo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ProdutoRepository _produtoRepository;

        public HomeController(ILogger<HomeController> logger, ProdutoRepository produtoRepositorio)

        {
            _logger = logger;
            _produtoRepository = produtoRepositorio;

            }

        public async Task<IActionResult> Index()
        {
            var produtos = await _produtoRepository.TodosProdutos();
            return View(produtos);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
