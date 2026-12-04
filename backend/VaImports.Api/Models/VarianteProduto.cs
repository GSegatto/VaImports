namespace VaImports.Api.Models;

public class VarianteProduto
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public string Nome { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }
}
