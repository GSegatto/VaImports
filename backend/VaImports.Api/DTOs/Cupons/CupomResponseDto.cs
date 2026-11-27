namespace VaImports.Api.DTOs.Cupons;

public class CupomResponseDto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string TipoDesconto { get; set; } = string.Empty;
    public decimal ValorDesconto { get; set; }
    public decimal? ValorMinimoPedido { get; set; }
    public int? LimiteUtilizacoes { get; set; }
    public int Utilizacoes { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataValidade { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataModificacao { get; set; }
}