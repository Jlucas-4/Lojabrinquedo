using Lojabrinquedo.Repositorio;

namespace ProjetoBrinquedos.Models
{
    public class ItemCarrinho
    {
        public int ProdutoId { get; set; }
        public ProdutoRepository Produto { get; set; }
        public int Quantidade { get; set; }
        public decimal Preco { get; set; }

        public decimal Total => Quantidade * Preco;
    }
}