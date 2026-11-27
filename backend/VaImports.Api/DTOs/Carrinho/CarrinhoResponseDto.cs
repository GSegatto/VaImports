namespace VaImports.Api.DTOs.Carrinho;

public class CarrinhoResponseDto
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public List<ItemCarrinhoResponseDto> Itens { get; set; } = new();

    public decimal Total { get; set; }
}