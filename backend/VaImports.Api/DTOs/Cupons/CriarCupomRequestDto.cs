
using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs.Cupons;

public class CriarCupomRequestDto
{
    [Required(ErrorMessage = "O código do cupom é obrigatório.")]
    [StringLength(50, ErrorMessage = "O código deve ter no máximo 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O tipo de desconto é obrigatório.")]
    public string TipoDesconto { get; set; } = string.Empty;

    [Range(typeof(decimal), "0,01", "1000000",
        ErrorMessage = "O valor do desconto deve ser maior que zero.")]
    public decimal ValorDesconto { get; set; }

    [Range(typeof(decimal), "0", "1000000",
        ErrorMessage = "O valor mínimo do pedido não pode ser negativo.")]
    public decimal? ValorMinimoPedido { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "O limite de utilizações deve ser maior que zero.")]
    public int? LimiteUtilizacoes { get; set; }

    [Required(ErrorMessage = "A data de início é obrigatória.")]
    public DateTime DataInicio { get; set; }

    [Required(ErrorMessage = "A data de validade é obrigatória.")]
    public DateTime DataValidade { get; set; }
}
