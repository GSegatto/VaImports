namespace VaImports.Api.Models;

public class Categoria
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}