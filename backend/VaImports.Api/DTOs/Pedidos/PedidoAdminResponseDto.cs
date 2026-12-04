namespace VaImports.Api.DTOs.Pedidos;

public class PedidoAdminResponseDto
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public string NomeCliente { get; set; } = string.Empty;

    public string EmailCliente { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal Desconto { get; set; }

    public decimal Frete { get; set; }

    public decimal Total { get; set; }

    public string? CodigoCupom { get; set; }

    public int QuantidadeItens { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime? DataModificacao { get; set; }
}