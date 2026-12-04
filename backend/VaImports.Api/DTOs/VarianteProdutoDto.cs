using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs;

public class VarianteProdutoDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Informe a capacidade da variante.")]
    [StringLength(50, ErrorMessage = "A capacidade deve ter no máximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    public int Estoque { get; set; }

    public bool Ativo { get; set; } = true;
}
