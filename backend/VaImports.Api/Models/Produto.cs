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

    public bool Destaque { get; set; } = false;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime? DataModificacao { get; set; }

    // Relacionamento com Categoria
    public int CategoriaId { get; set; }

    public Categoria Categoria { get; set; } = null!;

    // Relacionamento com Variantes
    public ICollection<VarianteProduto> Variantes { get; set; }
        = new List<VarianteProduto>();

    // Galeria de imagens
    public ICollection<ImagemProduto> Imagens { get; set; }
        = new List<ImagemProduto>();
}