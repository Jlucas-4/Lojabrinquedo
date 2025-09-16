using Lojabrinquedo.Models;
using Lojabrinquedo.Repositorio;

namespace Lojabrinquedo.Repositorio
{
    public class CarrinhoRepository
    {
        public int ProdutoId { get; set; }
        public ProdutoRepository Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }

        public decimal Total => Quantidade * Preco;
    }
}
