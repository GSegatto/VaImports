
namespace VaImports.Api.Models;

public class Pedido
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int? CupomId { get; set; }
    public Cupom? Cupom { get; set; }

    public string? CodigoCupom { get; set; }

    public string Cep { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Rua { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }

    public decimal Subtotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Frete { get; set; }
    public decimal Total { get; set; }

    public PedidoStatus Status { get; set; } = PedidoStatus.Pendente;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataModificacao { get; set; }

    // Controle do prazo de pagamento e dos recursos já processados.
    public DateTime? DataExpiracao { get; set; }

    public bool EstoqueBaixado { get; set; } = false;

    public bool CupomUtilizado { get; set; } = false;

    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
}
