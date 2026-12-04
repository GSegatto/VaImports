namespace VaImports.Api.Models;

public class ItemCarrinho
{
    public int Id { get; set; }

    public int CarrinhoId { get; set; }
    public Carrinho Carrinho { get; set; } = null!;

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;
    public int? VarianteProdutoId { get; set; }
    public VarianteProduto? VarianteProduto { get; set; }

    public int Quantidade { get; set; }

    public decimal PrecoUnitario { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }
}