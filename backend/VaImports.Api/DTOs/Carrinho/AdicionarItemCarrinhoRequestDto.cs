using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs.Carrinho;

public class AdicionarItemCarrinhoRequestDto
{
    [Required(ErrorMessage = "O produto é obrigatório.")]
    [Range(1, int.MaxValue, ErrorMessage = "Informe um produto válido.")]
    public int ProdutoId { get; set; }

    public int? VarianteProdutoId { get; set; }

    [Required(ErrorMessage = "A quantidade é obrigatória.")]
    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser maior que zero.")]
    public int Quantidade { get; set; }
}