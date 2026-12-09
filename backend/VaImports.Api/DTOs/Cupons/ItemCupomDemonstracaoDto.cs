using System.ComponentModel.DataAnnotations;

namespace VaImports.Api.DTOs.Cupons;

public class ItemCupomDemonstracaoDto
{
    [Range(1, int.MaxValue)]
    public int ProdutoId { get; set; }

    public int? VarianteProdutoId { get; set; }

    [Range(1, 100)]
    public int Quantidade { get; set; }
}