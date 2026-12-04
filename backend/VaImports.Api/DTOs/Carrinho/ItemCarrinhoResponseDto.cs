namespace VaImports.Api.DTOs.Carrinho;

public class ItemCarrinhoResponseDto
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }

    public int? VarianteProdutoId { get; set; }

    public string? NomeVariante { get; set; }

    public string NomeProduto { get; set; } = string.Empty;

    public string? ImagemUrl { get; set; }

    public int Quantidade { get; set; }

    public decimal PrecoUnitario { get; set; }

    public decimal Subtotal { get; set; }
}