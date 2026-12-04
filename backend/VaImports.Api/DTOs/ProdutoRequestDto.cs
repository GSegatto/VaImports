using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs;

public class ProdutoRequestDto
{
    [Required(ErrorMessage = "O nome do produto é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome do produto deve ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    public int Estoque { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "O peso deve ser maior que zero.")]
    public decimal Peso { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "A altura deve ser maior que zero.")]
    public decimal Altura { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "A largura deve ser maior que zero.")]
    public decimal Largura { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "O comprimento deve ser maior que zero.")]
    public decimal Comprimento { get; set; }

    public string? ImagemUrl { get; set; }

    public bool Ativo { get; set; } = true;

    public bool Destaque { get; set; } = false;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione uma categoria válida.")]
    public int CategoriaId { get; set; }

    public List<VarianteProdutoDto>? Variantes { get; set; }

    public List<ImagemProdutoDto>? Imagens { get; set; }
}
