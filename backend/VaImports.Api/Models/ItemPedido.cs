
namespace VaImports.Api.Models;

public class ItemPedido
{
    public int Id { get; set; }

    // Pedido ao qual o item pertence.
    public int PedidoId { get; set; }
    public Pedido Pedido { get; set; } = null!;

    // Produto comprado.
    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;
    public int? VarianteProdutoId { get; set; }
    public VarianteProduto? VarianteProduto { get; set; }

    // Dados registrados no momento da compra.
    public string NomeProduto { get; set; } = string.Empty;
    public string? NomeVariante { get; set; }
    public string? ImagemUrl { get; set; }

    // Quantidade e preço praticado na compra.
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
