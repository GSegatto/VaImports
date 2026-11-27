namespace VaImports.Api.Models;

public class Cupom
{
    public int Id { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string TipoDesconto { get; set; } = string.Empty;

    public decimal ValorDesconto { get; set; }

    public decimal? ValorMinimoPedido { get; set; }

    public int? LimiteUtilizacoes { get; set; }

    public int Utilizacoes { get; set; } = 0;

    public DateTime DataInicio { get; set; }

    public DateTime DataValidade { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }
}