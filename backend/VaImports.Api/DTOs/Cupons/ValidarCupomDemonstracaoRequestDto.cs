using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs.Cupons;

public class ValidarCupomDemonstracaoRequestDto
{
    [Required]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    [MaxLength(50)]
    public List<ItemCupomDemonstracaoDto> Itens { get; set; } = new();
}