namespace VaImports.Api.DTOs;

public class ProdutoResponseDto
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

    public bool Ativo { get; set; }

    public bool Destaque { get; set; }

    public DateTime DataCriacao { get; set; }

    public DateTime? DataModificacao { get; set; }

    public int CategoriaId { get; set; }

    public string CategoriaNome { get; set; } = string.Empty;

    public List<VarianteProdutoDto> Variantes { get; set; } = new();

    public List<ImagemProdutoDto> Imagens { get; set; } = new();
}
