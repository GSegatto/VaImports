namespace VaImports.Api.DTOs.Pagamentos;

public class PagamentoResponseDto
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public string Metodo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? CodigoTransacao { get; set; }
    public string? PixCopiaECola { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataModificacao { get; set; }
}