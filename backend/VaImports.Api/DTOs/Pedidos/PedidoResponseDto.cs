namespace VaImports.Api.DTOs.Pedidos;

public class PedidoResponseDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }

    public string? CodigoCupom { get; set; }

    public string Cep { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Rua { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }

    public List<ItemPedidoResponseDto> Itens { get; set; } = new();

    public decimal Subtotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Frete { get; set; }
    public decimal Total { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; }
    public DateTime? DataModificacao { get; set; }

    public DateTime? DataExpiracao { get; set; }
}