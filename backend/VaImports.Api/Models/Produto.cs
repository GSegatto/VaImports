namespace VaImports.Api.Models;

public class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public decimal Preco { get; set; }

    public int Estoque { get; set; }

    public decimal Peso { get; set; }

    public decimal Altura { get; set; }

    public decimal Largura { get; set; }

    public decimal Comprimento { get; set; }

    public string? ImagemUrl { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }

    // Relacionamento com Categoria
    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;
}